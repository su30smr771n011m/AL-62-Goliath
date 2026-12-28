# AL-62 Goliath 1.0.1

For Nuclear Option 0.35.4 on Windows x64 with BepInEx 5.

The gunship of the Goliath family. From the hold backwards it is close to the VL-62, the front is new. Both can be installed side by side, neither needs the other.

## New in 1.0.1

- **Crash with DirectX 12.** With the game started in DirectX 12 (launch option `-force-d3d12`), it crashed as soon as you clicked FLY. The map on the cockpit screen was stored in a colour format that DirectX 12 cannot use this way. It looks the same as before and now works with both.
- **Rotor power dial.** The number and needle for the rotor on the engine screen jumped between the power of one rotor and of both. They now hold steady and show both together.
- **Time and range left.** The two estimates on the flight page wandered up and down by a few percent. They are steady now.
- **Rotor explosion on ejection.** The fire and smoke stayed where they went off while the aircraft flew on. They now leave with its speed and fall behind gradually.
- **Side intakes.** The paint around the grilles now comes from the installed game while it runs, like the rest of the shared parts, and is no longer in the download. The edges look a little softer and more worn than before.

Nothing else changed.

## The aircraft

- 29.6 m long, 28 m rotors, 32 t empty, up to 80 t at take-off.
- Two coaxial rotors with five blades each. Three engines with 23 MW together: 8.6 MW in the middle, 7.2 MW on each side. With the middle engine dead the other two still hold a hover at 43 t.
- Two pusher fans, worked by hand. About 425 km/h in level flight. The wing carries a good part of the weight at speed.
- **Armoured tandem cockpit** with thick green glass, doors and consoles of its own for both seats.
- **Ejection:** the roof panes and the rotor blades fly off, then a rocket on a line pulls each crew member out through the roof.
- Hold of 3.9 x 4.5 x 12 m with a wide rear ramp, for vehicles of up to 40 t. The T9K45 of the PALA mod fits.
- Cockpit screens: map with terrain and radar returns, flight page, a stores page that shows every pylon and the load in the hold, fans, engines and a damage picture.
- Eight liveries.

## Weapons and sensors

- **Chin gun:** 35 mm in a recoil-damped mount. It turns 110 degrees to each side. Three belts: a mix of explosive shells and sabots with 300 rounds, explosive shells with a proximity fuse with 300, armour piercing darts with 150. Shells burst by themselves after 5 km. With the wheels down it locks straight ahead.
- **Ten wing pylons,** from 2.5 t next to the body to 0.5 t at the tip. They only show when something hangs on them. Own racks include AGM-68 x4 and x6 and AGM-48 x8 and x16.
- **Sight and laser** behind two panes under the chin. The laser marks up to four targets at up to 15 km.
- **Nose radar,** always on board: aircraft at up to 40 km, tanks at about 15 km and ships at about 30 km, 60 degrees to each side.
- **Mast radar,** optional, takes the place of the nose radar: aircraft at up to 100 km all around, tanks at about 25 km and ships at about 50 km with a clear line of sight, plus a passive radar locator.
- 192 flares in two side pods, jammer, warning for missiles all around.

## Handling

- Wheel brakes hold while you stand and let go when you use the fans or push the stick well forward.
- Flight Assist off gives direct law: the stick goes straight to rotor and tail, without limits. Trim stays.
- Wings, fins, engines, intakes and flare pods take damage on their own. Behind every hole there is an inside, and a wing or a rotor blade breaks where it was hit.

## Tested

The author has flown test versions of the AL-62 in the full game since 24 December 2026.

Version 1.0.0 was checked offline in a separate copy of the game, version 0.35.4, next to the VL-62 1.0.1: it loads without errors, stands still with the brakes on and the collective up, starts rolling with the fans, stops by itself after 21 m, takes off with 44 t, holds a hover with every part intact, and both crew members get out. All eight liveries were looked at from six sides, and three of them next to the last test version. It also loads without a graphics card, as on a server. Nothing more was tried there.

This exact build differs from it only in the paint of the side intakes, in the picture format of the map, in the rotor power dial, in how time and range left are worked out and in the smoke of the rotor explosion. It was flown offline in a separate copy of the game together with the VL-62 1.0.2: start-up, hover, full climb, cruise, 30 t of extra weight and one engine lost. The dial showed the power of both rotors without a jump, and no other number on the screens jumped back and forth. The smoke fix was added after that and checked with an ejection at 200 km/h: the smoke leaves with the aircraft and both crew members come down alive. The map fix came last: the crash was repeated with the old version under DirectX 12, then this one was spawned and flown under DirectX 12 and DirectX 11, alone and next to the VL-62 1.0.2, without a crash. The map was compared with the old one, and the side intakes on four liveries.

Checked in earlier test versions: loading and unloading the T9K45, the cockpit screens, the mast radar and nose radar, damage and torn off wings. Rotors, engines, gun and pylons are the same as in the VL-62, see its release notes.

## Known limits

- Multiplayer has not been tested. There is no version check on joining. Everyone needs the same version.
- Not tested either: flying with the T9K45 on board and dropping it from the air, following a target with the sight, sling loads, autohover, and the nuclear loads.
- With a T9K45 in the hold the aircraft is over its take-off weight if you also fill the pylons.
- On soft ground a fully loaded aircraft can get stuck.
- The T9K42 and the Linebreakers do not fit into the hold.
- Liveries from the Workshop do not work on it.
