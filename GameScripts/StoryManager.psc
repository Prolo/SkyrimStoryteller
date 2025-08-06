Scriptname StoryManager extends Quest

Import SKSE  ; Required for SetDisplayName
Import Utility

ActorBase Property MyActorBase Auto
ActorBase Property Advisor Auto
ActorBase Property Arcane Auto
ActorBase Property Cunning Auto
ActorBase Property Envoy Auto
ActorBase Property ForbiddenMagic Auto
ActorBase Property Leader Auto
ActorBase Property OldPower Auto
ActorBase Property Revolutionary Auto
ActorBase Property Ruler Auto
ActorBase Property NobleWarrior Auto

Event OnInit()
    ;Debug.Trace(">>> StoryManager OnInit called again")
EndEvent

Function Spawn(String displayName, String templateName)
    if templateName == "Advisor"
        SpawnFromTemplate(Advisor, displayName)
    elseif templateName == "Arcane"
        SpawnFromTemplate(Arcane, displayName)
    elseif templateName == "Cunning"
        SpawnFromTemplate(Cunning, displayName)
    elseif templateName == "Envoy"
        SpawnFromTemplate(Envoy, displayName)
    elseif templateName == "ForbiddenMagic"
        SpawnFromTemplate(ForbiddenMagic, displayName)
    elseif templateName == "Leader"
        SpawnFromTemplate(Leader, displayName)
    elseif templateName == "OldPower"
        SpawnFromTemplate(OldPower, displayName)
    elseif templateName == "Revolutionary"
        SpawnFromTemplate(Revolutionary, displayName)
    elseif templateName == "Ruler"
        SpawnFromTemplate(Ruler, displayName)
    elseif templateName == "NobleWarrior"
        SpawnFromTemplate(NobleWarrior, displayName)
    else
        SpawnFromTemplate(MyActorBase, displayName)
    endif
EndFunction

Function Message(String title, String intro)
	Debug.MessageBox(title + "\n\n" + intro)
EndFunction

Function UpdateMessage(String text)
	Debug.Notification(text)
EndFunction

Function SpawnFromTemplate(ActorBase template, String displayName)
    ;Debug.Notification(">>> selectedTemplate: " + template.GetName())
    ;Debug.Notification(">>> displayName: " + displayName)

    Actor spawned = Game.GetPlayer().PlaceActorAtMe(template)

    if spawned
        spawned.SetDisplayName(displayName, true)
        ;Debug.Notification(">>> Spawned actor and set name to: " + displayName)
    else
       ; Debug.Notification(">>> Failed to spawn actor")
    endif
EndFunction
