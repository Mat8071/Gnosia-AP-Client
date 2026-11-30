# Introduction
Some of the regions and locations of the AP World can be accessed without having some of the items that are required by logic.
This could be for various reasons that can be divided into two groups:
1. Doing so would be potentially annoying or time consuming (including unlikely rng outcomes) or require the use of less-known mechanics or glitches.
Once a location is reachable OoL using one of these methods, it stays accessible in the same way for the rest of the playthrough.
2. Doing so requires the player to have made specific choices during character creation, dialogue or in the way of using certain consumable items, or can only be done this way *before* getting a certain item or in certain scripted loops that stop appearing after completing them.
Completing a location using one of these methods may become impossible later in the game or require you to start a new save or reload a loop multiple times.

All of the cases in group 1 are covered by "glitched" logic in UT. This means if you can reach a location using one of these methods, the location will appear yellow in UT.
The reasoning behind each one of these is in a comment in [this AP World file](https://github.com/Mat8071/Gnosia-Archipelago-Randomizer/blob/main/worlds/gnosia/rules.py).
You can search for `is_glitch_logic`, `entrance_to_soft_rule`, `location_to_soft_rule` and `optional_soft` to find these comments more easily.
I might also add that information here eventually, but that's not a priority right now.

The cases in group 2 are not covered by "glitched" logic, but they will be documented in this file, in case anyone wants to get absolutely every possible location they can while waiting for new items.

Note: **It is never required** to complete a location Out-of-Logic. Keep in mind that completing a location Out-of-Logic may be extremely difficult, annoying or time consuming, unlike for In-Logic locations (though this isn't always the case).

## OoL Regions & Locations that require specific character creation choices
None for now...

## OoL Regions & Locations that require specific dialogue choices
None for now...

## OoL Regions & Locations that require using consumable items in specific ways
None for now...

## OoL Regions & Locations that require you to *NOT* have received one or more specific items
None for now...

## OoL Regions & Locations that can only be done during certain scripted loops
- Step Forward Event: can be reached without having Setsu while in any Tutorial Loop between 6 and 13 (Because the tutorial loops don't restrict characters)

Additionally, the following regions and locations have all been confirmed to be reachable using the same method (described below) if the only missing requirements are characters or a bigger crew number:
- Raqio Quiz - Definite Human/Enemy
- Exaggerate Event
- Say You're Human Event
- Tears Go By
- Gina Note 3 Event
- Jonas Note 3 Event
- Shower Room - Raqio
- Kukrushka & Otome Note Event
- Flowers

Method: This requires you to have unlocked the Bug Role (typically by receiving it as an item, though it may depend on your yaml options). 
On the first loop after unlocking the Bug Role (or loop 15 at the earliest), a tutorial loop where Setsu explains the role will always be played.
During this loop, all 14 NPCs are present, so character and crew number requirements for their events are satisfied without having the corresponding item.
For this method to be reusable, you will need to either repeatedly reload this loop or start a new save until you get to it.
You can safely reload the loop as long as you don't go past the result screen.

Note: as far as I know this method should be usable to get to virtually any event as long as all you're missing is characters or a bigger crew number, but not all of them have been confirmed to be actually possible in practice.
The only one I'm almost sure is impossible is the Kukrushka the Guard event (because it does its own setup while creating the loop). As for the others, I don't know for sure.
