#include <ShlObj.h>  // for SHGetFolderPathW
#include <Windows.h>

#include <filesystem>
#include <fstream>
#include <optional>
#include <string>

#pragma comment(lib, "Shell32.lib")

std::atomic<bool> commandRunning = false;

bool CallPapyrusFunction(const char* scriptName, const RE::BSFixedString& functionName,
                         const char* questEditorID, RE::BSScript::IFunctionArguments* args) {
    auto* vm = RE::BSScript::Internal::VirtualMachine::GetSingleton();
    if (!vm) {
        RE::ConsoleLog::GetSingleton()->Print("[Error] VM not found");
        return false;
    }

    RE::TESForm* form = RE::TESForm::LookupByEditorID(questEditorID);
    RE::TESQuest* quest = form ? form->As<RE::TESQuest>() : nullptr;

    if (!quest) {
        RE::ConsoleLog::GetSingleton()->Print("[Error] Quest not found");
        return false;
    }

    auto* policy = vm->GetObjectHandlePolicy();
    if (!policy) {
        RE::ConsoleLog::GetSingleton()->Print("[Error] Handle policy not found");
        return false;
    }

    RE::VMHandle questHandle = policy->GetHandleForObject(quest->GetFormType(), quest);
    if (questHandle == policy->EmptyHandle()) {
        RE::ConsoleLog::GetSingleton()->Print("[Error] Empty handle for quest");
        return false;
    }

    auto callback = RE::BSTSmartPointer<RE::BSScript::IStackCallbackFunctor>();
    //bool success = vm->DispatchStaticCall(scriptName, functionName, args, callback);
    RE::BSTSmartPointer<RE::BSScript::Object> scriptObject;
    if (!vm->FindBoundObject(questHandle, scriptName, scriptObject)) {
        RE::ConsoleLog::GetSingleton()->Print("[Error] Bound object not found");
        return false;
    }

    bool success = vm->DispatchMethodCall1(scriptObject, functionName, args, callback);


    if (!success) {
        RE::ConsoleLog::GetSingleton()->Print("[Error] Failed to dispatch method call to Papyrus");
    } else {
        RE::ConsoleLog::GetSingleton()->Print("[Success] Method dispatched to Papyrus");
    }

    return success;
}

std::optional<std::string> ReadCommandFromFile() {
    wchar_t docPath[MAX_PATH];
    if (FAILED(SHGetFolderPathW(nullptr, CSIDL_MYDOCUMENTS, nullptr, SHGFP_TYPE_CURRENT, docPath))) return std::nullopt;

    std::filesystem::path commandPath =
        std::filesystem::path(docPath) / "My Games" / "Skyrim Special Edition" / "storymgr_command.txt";

    if (!std::filesystem::exists(commandPath)) return std::nullopt;

    std::ifstream inFile(commandPath);
    std::string command;
    std::getline(inFile, command);
    inFile.close();
    std::filesystem::remove(commandPath);

    return command;
}

//void HandleCommand(const std::string& command) {
//    size_t at = command.find('@');
//    if (at == std::string::npos) return;
//
//    std::string type = command.substr(0, at);
//    std::string param = command.substr(at + 1);
//
//    if (type == "spawn_character") {
//        SKSE::GetTaskInterface()->AddUITask([param]() {
//            //auto args = RE::MakeFunctionArguments<RE::BSFixedString>(param.c_str());
//            //auto args = RE::MakeFunctionArguments(5);
//            //CallPapyrusFunction("StoryManager", "TriggerSpawn", "StoryQuest", args);
//            //auto args = RE::MakeFunctionArguments<RE::BSFixedString>(RE::BSFixedString("test string"));
//            auto args = RE::MakeFunctionArguments<RE::BSFixedString>(RE::BSFixedString(param));
//            CallPapyrusFunction("StoryManager", "Spawn", "StoryQuest", args);
//            //RE::ConsoleLog::GetSingleton()->Print("[Story Manager] Hello from main thread");
//
//            commandRunning = false;  // NEW: Mark command as complete
//        });
//    }
//} 

void HandleCommand(const std::string& command) {
    size_t at1 = command.find('@');
    if (at1 == std::string::npos) return;

    std::string type = command.substr(0, at1);
    std::string rest = command.substr(at1 + 1);

    if (type == "spawn_character") {
        size_t at2 = rest.find('@');
        if (at2 == std::string::npos) return;

        std::string param1 = rest.substr(0, at2);        // npc_name
        std::string param2 = rest.substr(at2 + 1);       // template_name

        SKSE::GetTaskInterface()->AddUITask([param1, param2]() {
            auto args = RE::MakeFunctionArguments<RE::BSFixedString, RE::BSFixedString>(
                RE::BSFixedString(param1),
                RE::BSFixedString(param2)
            );
            CallPapyrusFunction("StoryManager", "Spawn", "StoryQuest", args);
            commandRunning = false;
        });
    } 
    else if (type == "display_message") {
        size_t at2 = rest.find('@');
        if (at2 == std::string::npos) return;

        std::string param1 = rest.substr(0, at2);   
        std::string param2 = rest.substr(at2 + 1);  

        SKSE::GetTaskInterface()->AddUITask([param1, param2]() {
            auto args = RE::MakeFunctionArguments<RE::BSFixedString, RE::BSFixedString>(RE::BSFixedString(param1),
                                                                                        RE::BSFixedString(param2));
            CallPapyrusFunction("StoryManager", "Message", "StoryQuest", args);
            commandRunning = false;
        });
    }
    else if (type == "update_message") {
        std::string message = rest;

        SKSE::GetTaskInterface()->AddUITask([message]() {
            auto args = RE::MakeFunctionArguments<RE::BSFixedString>(RE::BSFixedString(message));
            CallPapyrusFunction("StoryManager", "UpdateMessage", "StoryQuest", args);
            commandRunning = false;
        });
    }
}



void StartCommandPolling() {
    std::thread([]() {
        while (true) {
            if (!commandRunning) {  // NEW: Only read if not already running a command
                auto command = ReadCommandFromFile();
                if (command.has_value()) {
                    commandRunning = true;  // NEW: Lock to prevent overlap
                    HandleCommand(command.value());
                }
            }

            std::this_thread::sleep_for(std::chrono::seconds(1));
        }
    }).detach();
}

SKSEPluginLoad(const SKSE::LoadInterface* skse) {
    SKSE::Init(skse);

    SKSE::GetMessagingInterface()->RegisterListener([](SKSE::MessagingInterface::Message* message) {
        if (message->type == SKSE::MessagingInterface::kPostLoadGame ||
            message->type == SKSE::MessagingInterface::kNewGame) {
            //auto args = RE::MakeFunctionArguments<int>(5);
            //CallPapyrusFunction("StoryManager", "MyFunction", "StoryQuest", args);


            //PollForCommands();
            StartCommandPolling();
        }
    });

    return true;
}


//SKSEPluginLoad(const SKSE::LoadInterface* skse) {
//    SKSE::Init(skse);
//
//
//    SKSE::GetMessagingInterface()->RegisterListener([](SKSE::MessagingInterface::Message* message) {
//        if (message->type == SKSE::MessagingInterface::kPostLoadGame) {
//
//                auto* vm = RE::BSScript::Internal::VirtualMachine::GetSingleton();
//
//            if (!vm) {
//                RE::ConsoleLog::GetSingleton()->Print("[Error] VM not found");
//            }
//
//            const RE::BSFixedString scriptName("StoryManager");
//            const RE::BSFixedString functionName("MyFunction");
//
//            RE::TESForm* form = RE::TESForm::LookupByEditorID("StoryQuest");
//            RE::TESQuest* quest = form ? form->As<RE::TESQuest>() : nullptr;
//
//            if (!quest) {
//                RE::ConsoleLog::GetSingleton()->Print("[Error] Quest not found");
//            }
//
//            auto* policy = vm->GetObjectHandlePolicy();
//            if (!policy) {
//                RE::ConsoleLog::GetSingleton()->Print("[Error] Handle policy not found");
//            }
//
//            RE::VMHandle questHandle = policy->GetHandleForObject(quest->GetFormType(), quest);
//            if (questHandle == policy->EmptyHandle()) {
//                RE::ConsoleLog::GetSingleton()->Print("[Error] Empty handle for quest");
//            }
//
//            // int argValue = 5;
//            auto args = RE::MakeFunctionArguments();
//
//            auto callback = RE::BSTSmartPointer<RE::BSScript::IStackCallbackFunctor>();
//
//            bool success = vm->DispatchStaticCall(scriptName, functionName, args, callback);
//
//            if (!success) {
//                RE::ConsoleLog::GetSingleton()->Print("[Error] Failed to dispatch method call to Papyrus");
//            } else {
//                RE::ConsoleLog::GetSingleton()->Print("[Success] Method dispatched to Papyrus");
//            }
//
//
//
//        }
//    });
//
//
//    return true;
//}

