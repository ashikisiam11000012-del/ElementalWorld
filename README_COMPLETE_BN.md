# ELEMENTAL WORLD — Complete Unity Starter

এটি Unity 2022.3 LTS + URP ভিত্তিক Android/PC RPG starter project।

## চালু করার নিয়ম
1. ZIP Extract করো।
2. Unity Hub > Add > Extract করা `ElementalWorld_Complete` ফোল্ডার সিলেক্ট করো।
3. Unity Editor-এ প্রজেক্ট খুলে import শেষ হওয়া পর্যন্ত অপেক্ষা করো।
4. Menu থেকে `Elemental World > Build Playable Demo Scene` চাপো।
5. `Assets/Scenes/Main.unity` scene খুলে Play চাপো।

## Controls
- PC: WASD, Shift, Space, Left Mouse, Q, 1–4
- Android: Unity UI Button/Joystick তৈরি করে `PlayerController`, `PlayerCombat`, `MobileButtonBridge` public methods-এ OnClick/drag bind করো।
- PC mouse look: Right Mouse ধরে mouse নাড়াও।

## Android APK
File > Build Settings > Android > Switch Platform।
Player Settings-এ Package Name দাও, Orientation Landscape করো, Build চাপো।
Android Build Support, SDK, NDK, OpenJDK Unity Hub-এ install থাকতে হবে।

## PC Build
File > Build Settings > Windows, Mac, Linux > Windows > x86_64 > Build।

## অন্তর্ভুক্ত
- Procedural world, player movement, third-person camera
- Sword attack, elemental spell, enemy chase/attack
- Health, quest, save/load, pickup, day/night cycle
- URP configuration guide এবং editor scene builder

## সীমাবদ্ধতা
এই প্রজেক্টটি চালানো যায় এমন প্রোটোটাইপ/স্টার্টার গেম। Genshin Impact-এর সমমানের বিশাল authored world, production character models, motion-captured animations, voice acting, cinematic quests বা polished mobile UI এতে নেই। এগুলোর জন্য আলাদা licensed/original 3D assets ও content production প্রয়োজন। Procedural world বর্তমানে primitive placeholder geometry ব্যবহার করে।
