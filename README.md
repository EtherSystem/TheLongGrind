# The Long Grind

The Long Grind is a very late game goal for The Long Dark: turn the resources you no longer need into points, then spend those points on tiny upgrades of your survivor.

A single level does almost nothing. A hundred of them do.

*You survived, it's great, I'm happy for you. But now what are you gonna do with those 40 wolf pelts?*

![The upgrade tree](Assets/tree.jpg)

## Overview

The Long Grind is built around one loop: gather, convert, upgrade, repeat.

- Find the old grinder hidden on Great Bear, and carry your items to it.
- Turn the items stored in it into points.
- Spend the points in a tree of 24 upgrades, split into 6 branches.
- Every level costs 5% more than the previous one, up to level 100.
- Open new paths in the tree by offering specific items.
- Reach the unique upgrade waiting at the end of each branch.
- Unlock **Bring It Home** to choose your own grinder, wherever you want (do that first, trust me, it's better for you).

There is no prestige and no passive income. Points only come from the items you give up, and converted items are gone for good.

The mod is meant for survival saves only, it does nothing in Wintermute. The DLC Tales from the Far Territory (TFTFT) is required.

## The Grinder

The grind starts on day 100 by default. From that day, there is only one grinder in the world: an old trunk that cannot be moved, picked up or broken down. It is hidden somewhere on Great Bear, in a place that is hard to reach and drawn at random for each save (thanks to the TLD Community for you great ideas of very annoying places to place those hehe).

The mod never tells you where it is, you have to look for it. Once you have opened it, its region is shown at the bottom of the grind tab.

<details>
<summary><strong>Spoiler: the five possible regions</strong></summary>

- Timberwolf Mountain
- Hushed River Valley
- Bleak Inlet
- Desolation Point
- Transfer Pass

</details>

1. Open the grinder and put items in it. Nothing is ever converted on its own.
2. Use **CONVERT** for the selected item, or **CONVERT ALL** for everything that can be converted. The game shows the points you will get and asks for confirmation.
3. Open the grind tab, next to the other tabs of the inventory, and buy upgrades. This can be done from anywhere.

### Bring It Home

This upgrade stands next to the campfire, outside of the branches. It lets you choose your own grinder.

| Cost | Offering |
| --- | --- |
| 10,000 points | 30 Scrap Metal, 20 Reclaimed Wood, 10 Cured Leather |

Once you have it, open any container and choose **USE AS GRINDER**. You can only have one at a time, but you can release it from the grind tab and pick another one. The old grinder keeps working in you want to suffer again.

The travois and corpses cannot be used as a grinder, you weirdo, why would you try that ?

## Item Values

Every item has its own price:

```text
Points = Price × Quantity × Condition
```

Renewable items are worth less than items you can only find a limited number of times, and unique items are worth the most.

Here is few items cost to compare:
| Item | Points at full condition |
| --- | ---: |
| Stick, stone | 0.5 |
| Coal | 5 |
| Cloth | 8 |
| Raw meat and fish | 11 to 22 per kg, depending on the animal |
| Wolf pelt | 70 |
| Travois | 171 |
| Rifle | 200 |
| Moose hide | 300 |
| Bear skin bedroll | 567 |
| Gold nugget | 2000 |

A few rules:

- Partially eaten food and partially filled containers are only worth what is left in them.
- Ruined items are worth nothing.
- Items that are not in the price list cannot be converted. This includes Wintermute items and items added by other mods.

By default, the value of an item is shown at the end of its description.

## Upgrades

Every upgrade goes up to level 100, but it is split into three segments: **I** has 20 levels, **II** has 30 and **III** has 50. Each segment has its own gauge, and all of them add up.

Reaching level 10 in a segment gives access to the paths leaving it. A small padlock then appears in the middle of the path: click on it to select the path and see the offering it asks for.

1. Put the requested items in a grinder.
2. Stay in the same area as this grinder and open the grind tab.
3. Click on the padlock and use **OFFER**. For a unique upgrade, select the upgrade itself.

You can complete an offering bit by bit, over several trips. Offered items give no points and are gone for good. Every requested item is renewable. Hides and pelts are accepted fresh or cured.

### Metabolism

| Upgrade | Effect | Opened from | To open I | To open II | To open III |
| --- | --- | --- | --- | --- | --- |
| Slow Burn | You burn fewer calories | - | - | 5 kg of Venison (Cooked) | 10 kg of Bear Meat (Cooked) |
| Dry Spell | You get thirsty more slowly | Slow Burn I | 3 Birch Bark Tea | 10 Birch Bark Tea | 10 Cured Gut |
| Hibernation | You burn fewer calories and less water while sleeping | Slow Burn II | 1 Cured Black Bear Hide | 2 Cured Black Bear Hide | 1 Bear Skin Bedroll |
| Full Belly | You can store more calories | Slow Burn I | 2 kg of Rabbit (Cooked) | 10 kg of Rainbow Trout (Cooked) | 10 kg of Moose Meat (Cooked) |

### Endurance

| Upgrade | Effect | Opened from | To open I | To open II | To open III |
| --- | --- | --- | --- | --- | --- |
| Second Wind | You get tired more slowly | - | - | 5 Cured Rabbit Pelt | 3 Cured Deer Hide |
| Long Stride | Sprinting and climbing use less stamina | Second Wind I | 1 Cured Deer Hide | 1 Deerskin Boots | 1 Deerskin Pants |
| Pack Mule | You can carry more weight | Second Wind II | 10 Cured Leather | 1 Moose-Hide Satchel | 2 Cured Moose Hide |
| Deep Lungs | Extra stamina on top of your normal maximum | Second Wind I | 10 Crow Feather | 2 Cured Wolf Pelt | 1 Wolfskin Pants |

### Cold

| Upgrade | Effect | Opened from | To open I | To open II | To open III |
| --- | --- | --- | --- | --- | --- |
| Thick Skin | You lose warmth more slowly | - | - | 2 Cured Deer Hide | 1 Cured Black Bear Hide |
| Numb Fingers | Frostbite builds up more slowly | Thick Skin I | 3 Cured Rabbit Pelt | 1 Rabbitskin Mitts | 1 Rabbitskin Hat, 1 Rabbitskin Mitts |
| Windbreaker | The wind chill you feel is weaker | Thick Skin II | 2 Cured Wolf Pelt | 1 Wolfskin Coat | 1 Moose-Hide Cloak |
| Dry Layers | Your clothes get wet more slowly | Thick Skin I | 4 Cured Leather | 5 kg of Animal Fat | 1 Cured Moose Hide |

### Recovery

| Upgrade | Effect | Opened from | To open I | To open II | To open III |
| --- | --- | --- | --- | --- | --- |
| Hard To Kill | You recover more condition from every source | - | - | 10 Bandage, 10 Birch Bark Tea | 1 Cured Black Bear Hide |
| Quick Healer | Afflictions cured by rest need less sleep | Hard To Kill I | 5 Old Man's Beard Lichen | 5 Old Man's Beard Wound Dressing | 15 Old Man's Beard Wound Dressing |
| Iron Constitution | Extra condition on top of your normal maximum | Hard To Kill II | 10 Cured Gut | 1 Cured Moose Hide | 2 Cured Black Bear Hide |
| Stubborn | You lose less condition from hunger, thirst, cold and exhaustion | Hard To Kill I | 1 Cured Wolf Pelt | 3 Cured Wolf Pelt | 5 Cured Wolf Pelt |

### Wilderness

| Upgrade | Effect | Opened from | To open I | To open II | To open III |
| --- | --- | --- | --- | --- | --- |
| Sure Footed | You sprain your ankles and wrists less often on slopes | - | - | 5 Cured Leather | 1 Deerskin Boots |
| Soft Landing | Falls hurt you less | Sure Footed I | 10 Ptarmigan Down | 20 Ptarmigan Down | 10 Cured Rabbit Pelt |
| Thick Hide | Wolves, bears and cougars hurt you less | Sure Footed II | 3 Cured Wolf Pelt | 1 Cured Black Bear Hide | 1 Bearskin Coat |
| Faint Scent | Wildlife smells what you carry from less far | Sure Footed I | 10 Old Man's Beard Lichen | 10 Cured Gut | 3 Cured Wolf Pelt |

### Handiwork

| Upgrade | Effect | Opened from | To open I | To open II | To open III |
| --- | --- | --- | --- | --- | --- |
| Wrecker | You break down objects faster | - | - | 10 Scrap Metal | 30 Scrap Metal |
| Butcher | You harvest carcasses faster | Wrecker I | 5 Cured Gut | 3 Improvised Knife | 5 Improvised Hatchet |
| Quick Hands | You craft items faster | Wrecker II | 3 Survival Bow | 20 Simple Arrow | 1 Bearskin Coat |
| Quick Spark | You start fires faster | Wrecker I | 20 Cat Tail Head | 10 Prepared Birch Bark | 40 Coal |

### Unique Upgrades

There is one unique upgrade at the end of each branch. It is bought once, and it changes a rule instead of a number.

To unlock it, finish the two upgrades it is linked to, complete its offering, then pay 100,000 points.

| Unique upgrade | Effect | Recharge | Needs | Offering |
| --- | --- | --- | --- | --- |
| Empty Stomach | Hunger does not hurt you during the first 12 hours of starvation | 7 days | Slow Burn and Hibernation | 10 kg of Venison (Cooked), 10 kg of Wolf Meat (Cooked), 10 kg of Bear Meat (Cooked), 10 kg of Moose Meat (Cooked), 10 kg of Rabbit (Cooked), 10 kg of Ptarmigan (Cooked) |
| Second Breath | Your stamina is refilled when it runs out while sprinting | 1 day | Second Wind and Pack Mule | 1 Moose-Hide Satchel, 1 Wolfskin Coat, 1 Deerskin Boots |
| Last Ember | You get 25% of your warmth back when you start freezing | 7 days | Thick Skin and Windbreaker | 1 Bearskin Coat, 30 Coal |
| Not Today | A deadly blow leaves you at 5% condition | 60 days and a new offering | Hard To Kill and Iron Constitution | 1 Cured Black Bear Hide, 1 Cured Moose Hide, 10 Old Man's Beard Wound Dressing |
| Lucky Step | You avoid one sprain from a steep slope or a fall | 1 day | Sure Footed and Thick Hide | 1 Moose-Hide Cloak, 1 Deerskin Boots, 10 Cured Gut |
| Cat's Eyes | You can craft and repair in the dark | Always active | Wrecker and Quick Hands | 1 Wolfskin Coat, 1 Wolfskin Hat, 40 Coal |

A few details:

- The 12 hours of Empty Stomach start when hunger begins to hurt you. Eating does not reset them, and does not shorten the recharge.
- Not Today works against anything that empties your condition, bleeding and cold included. During an animal attack, it protects you until the end of the struggle. It does not save you from falling off a cliff or drowning under the ice.
- Lucky Step does not cover sprains caused by animals.
- Cat's Eyes does not cover reading, breaking down objects or harvesting.

## Balance

Default values:

| Setting | Value |
| --- | ---: |
| Cost of level 1, first upgrade of a branch | 100 points |
| Cost of level 1, upgrades opened from its segment I | 200 points |
| Cost of level 1, upgrade opened from its segment II | 400 points |
| Cost of a unique upgrade | 100,000 points |
| Cost of Bring It Home | 10,000 points |
| Cost increase per level | +5% |
| Bonus per level | 0.5% |
| Maximum level | 100 |

The cost keeps growing from one segment to the next: level 1 of segment II costs as much as level 21 of the whole upgrade.

What this means for the first upgrade of a branch, all segments together:

| Level | Cost of this level | Increase upgrades | Reduction upgrades |
| ---: | ---: | ---: | ---: |
| 1 | 100 | +0.5% | -0.5% |
| 10 | 155 | +5% | -4.8% |
| 50 | 1,092 | +25% | -20% |
| 100 | 12,524 | +50% | -33.3% |

Maxing out that single upgrade takes about 261,000 points. Maxing out the whole tree takes about 14.7 million, unique upgrades included.

Yes, it's expensive, that's the point.

## Interface

The upgrade tree has its own tab in the inventory. Hold the left mouse button and drag to move the tree, and use the mouse wheel to zoom.

The gauge around each segment fills up as you buy levels. Its color gets darker with each segment, or stays white if you prefer the vanilla look. Unique upgrades have a thinner ring that shows their recharge, and the time left is written in the tab.

## Customization

Most things can be configured through Mod Settings, including:

- the day the grind tab and the old grinder appear (day 100 by default)
- the cost increase per level, from 1% to 10%
- showing the value of items in their description
- vanilla or colored gauges, colored branch names and campfire
- animations
- the position of the grinder buttons

## Compatibility Notes

The Long Grind changes the values the game already uses instead of replacing its systems, so its bonuses are expected to stack with most mods.

There may be overlap and strange behavior with mods that:

- replace hunger, thirst, fatigue, cold or stamina entirely.
- set the carry weight to a fixed value.
- replace the crafting, breakdown or harvesting durations.
- rebuild the container, inventory or journal screens.
- replace what happens when you die, sprain a limb or fall.

The tables below are an **estimated compatibility matrix** based on the code of the mods from the TLD mod list. A green entry means that no conflict has been identified, it is not a guarantee for every version or load order.

### Mods to watch

| Mod | Estimated compatibility | Why |
| --- | --- | --- |
| **Sky Co-op** | 🔴 **Not supported** | It takes over hunger, thirst, sleep and saving for multiplayer. |
| **Safehouse Customization Plus** | 🟠 **Partial compatibility** | Picking up or moving your grinder can make it lose its identity. If that happens, release the grinder from the grind tab and choose it again. Your points and the items inside are not affected. The old grinder is not a decoration, so it should stay in place. |
| **Seamless Interiors** | 🟠 **Partial compatibility** | Interiors become part of the region, so a grinder chosen before installing or removing the mod will not be recognized anymore. Release it and choose it again. The old grinder is outdoors and is not affected. |
| **Hunger Revamped** | 🟡 **Compatible, balance changes** | Slow Burn only reduces the calories you burn, not the ones moved to or from your stored calories. Hunger Revamped works with percentages of the hunger bar, so with Full Belly you need more calories to be well fed, and you start starving a bit earlier. Empty Stomach starts when Hunger Revamped begins to hurt you, not when you reach 0 calories. |
| **Universal Tweaks** | 🟡 **Compatible, reload needed** | Pack Mule also applies to its additional carry weight. If you change that setting during a game, the total can be wrong until you change scene. |
| **Expanded Ai Framework** (Tracking Wolf) | 🟡 **Compatible, one upgrade ignored** | Tracking wolves always know where you are, so Faint Scent has no effect on them. |
| **Better Skill XP** | 🟡 **Compatible, slower skills** | It gives skill points based on the time spent. Quick Hands and Quick Spark shorten that time, so you will earn fewer skill points. |
| **Item Weight Tweaker** | 🟡 **Compatible, balance changes** | Meat and other items priced per kilogram are worth fewer points if you make them lighter. |
| **QoL** | 🟡 **Compatible, one option to avoid** | With its void trash can option, do not use a trash can as a grinder: the items inside are slowly ruined, and ruined items are worth nothing. |
| **Steam Railway** | 🟡 **Compatible, one upgrade ignored** | Bridge stages have a fixed duration, Quick Hands does not shorten them. |
| **Pathfinders Ascent** | 🟡 **Compatible, harder to reach** | It blocks many paths of Timberwolf Mountain, one of the possible regions of the old grinder. |
| **Lithar's Ridge**, **Friendly Inlet**, **Shortcuts**, **Great Bare Island** | 🟡 **Compatible, to check in game** | They add or remove objects in regions where the old grinder can be. It should stay reachable, but this was not tested. |
| **Survivor's Legacy** | 🟡 **Compatible, false death** | It shares your legacy as soon as the game tries to kill you, even when Not Today saves you. |

### Mods that touch the same systems without conflict

| Mod | Estimated compatibility | Why |
| --- | --- | --- |
| **Major Miseries** | 🟢 **Compatible, effects stack** | Its penalties are applied on top of your upgrades. Iron Constitution counts against the lost maximum condition, Soft Landing also lowers the risk of a broken leg, and locked gauges stay locked. Hard To Kill does not bring back a recovery that Major Miseries disabled. Thick Skin only affects the vanilla cold gauge, not the internal body temperature, and Quick Healer only affects vanilla afflictions. Lucky Step also avoids the severe sprain that would replace the vanilla one, but not a broken leg. After Last Ember, the cold gauge can still be locked. |
| **Minor Miseries** | 🟢 **Compatible, effects stack** | Back Pain removes its weight after the Pack Mule bonus, and the crafting penalties apply to the time already reduced by Quick Hands. |
| **Expanded Skills** | 🟢 **Compatible, effects stack** | Quick Spark, Quick Hands and Stubborn stack with the Fire Starting, Gunsmithing and Cooking buffs. Empty Stomach applies before or after the Cooking buff with the same result. |
| **WeatherOverhaul** | 🟢 **Compatible, effects stack** | It controls the weather, The Long Grind only changes how your survivor reacts to it. |
| **Muscle** | 🟢 **Compatible, effects stack** | Pack Mule also applies to the carry weight gained from muscle. Slow Burn does not change the calories Muscle counts as burned, but you will eat less often, which makes muscle harder to build. |
| **Carcass Yield Tweaker** | 🟢 **Compatible, effects stack** | Butcher applies first, then its own harvesting times. |
| **The Long Mood**, **Pain Component**, **Stalker Aids And Supplements** | 🟢 **Compatible, effects stack** | Their action time penalties apply to the time already reduced by your upgrades. |
| **Oxygen Levels**, **Sonic Mode**, **Cozy Cushions** | 🟢 **Compatible, effects stack** | Their stamina and fatigue changes stack with yours. |
| **Improved Afflictions**, **Afflictions And Buffs**, **Catch Cold Mod**, **Conditional Condition Loss**, **Sprainkle** | 🟢 **Compatible, effects stack** | They change afflictions, sprains or condition loss without replacing what your upgrades modify. Lucky Step also avoids the sprains of Improved Afflictions. |
| **Forager's Delight**, **Improved Clothing**, **Seamless Outdoors**, **Architect** | 🟢 **Compatible, effects stack** | Carry weight, wetness, body temperature and building times stack with your upgrades. |
| **Search Everything**, **Storage Problem**, **Improved Tales**, **Pause In Journal** | 🟢 **Compatible** | They change the container or journal screens in other places. |
| **House Lights**, **Relentless Night**, **Foods by 'Calorie Waltz'** | 🟢 **Compatible, effects stack** | They allow more light or more actions at night, Cat's Eyes adds to them. |
| **Infinite Cheat Death** | 🟢 **Compatible** | Not Today acts before death. If you die anyway, cheating death works as usual. |
| **Tiny Tweaks: Fall Death Goat** | 🟢 **Compatible** | Cliffs are not instantly deadly anymore, so Not Today can save you from these falls. |

### Mods that change how fast you earn points

These mods work fine, but they make resources easier to get, so the grind will be shorter: **Carcass Yield Tweaker**, **Harvest Yield Tweaker**, **Animal Respawn Time Mod**, **Renewable Gunpowder Mod**, **Tiny Tweaks: Plants Regrow**. **Teleporter** and **Shortcuts** make the trips to the old grinder much shorter. You can raise the cost increase per level in the settings to compensate.

Items added by item packs cannot be converted, see [Item Values](#item-values).

Not everything got tested in game ofc, so if you spot any weird behaviors or true incompatibilities, **PLEASE** report those to me with an issue on GitHub or directly on the TLDModding Discord server.

## Known Limits

- Offerings can only be made while you are in the same area as a grinder.
- Meat is taken by whole pieces, so an offering can take a bit more than needed.
- The grinder buttons and the tree need a mouse. A gamepad can reach the tab but cannot use the buttons.
- Thick Hide does not cover moose.
- Quick Hands does not cover the preparation of cooking recipes.

## For Developers

<details>
<summary><strong>Click to Expand</strong></summary>

### Console Commands

The following debug commands are available via the [Developer Console](https://github.com/DigitalzombieTLD/TLD-Developer-Console/).

These commands are intended strictly for testing and balancing.

---

**tlg_points [amount]**  
Adds points, or removes some with a negative amount. Without an amount, it shows your balance.

**tlg_free**  
Makes offerings free, or asks for them again. Levels and points are still needed.

**tlg_recharge**  
Makes all your unique upgrades ready again.

**tlg_grinder list**  
Shows the possible places of the old grinder, marks the one drawn for your save and writes them in the MelonLoader log.

**tlg_test**  
Checks that the upgrades really change the game: it doubles one bonus at a time, measures the effect, then puts your stats back. Close the console to start it.  
It does not cover unique upgrades. Some upgrades can only be checked once the game has used them, the test tells you what to do. The results are written in the console and in the MelonLoader log.

</details>

## Installation

1. You need to own the DLC TFTFT, the mod will not work properly without it.
2. Install MelonLoader 0.7.2 *non-nightly*.
3. Install [ModData](https://github.com/dommrogers/ModData) and [ModSettings](https://github.com/DigitalzombieTLD/ModSettings/).
4. Place `TheLongGrind.dll` inside your `Mods` folder.

## AI Notice

This project was developed with the assistance of AI tools.