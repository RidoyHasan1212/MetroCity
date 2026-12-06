# Metro City — Unity Android Starter Project

এটি Metro City-এর **প্রাথমিক playable foundation**, সম্পূর্ণ GTA-ধরনের গেম বা APK নয়।
Unity 2022.3 LTS দিয়ে খুলে প্রথমে scene generate করে Android build করতে হবে।

## অন্তর্ভুক্ত
- Procedural block-based city generator (রাস্তাঘাট, বিল্ডিং, ল্যাম্প, গাছ)
- Third-person player movement
- Follow camera
- Basic vehicle controller এবং enter/exit framework
- Mission trigger framework
- Android quality bootstrap
- GitHub Actions / GameCI workflow template

## Unity-তে চালানোর ধাপ
1. Unity Hub-এ Unity 2022.3 LTS + Android Build Support (SDK/NDK/OpenJDK) install করো।
2. এই ফোল্ডার Unity project হিসেবে ওপেন করো।
3. `Assets/Scenes` নামে folder তৈরি করে `MetroCity.unity` scene বানাও।
4. `Assets/Editor/MetroCitySetup.cs` ফাইলের `MetroCity > Create Demo Scene` মেনু চালাও।
5. Play চাপলে procedural demo city তৈরি হবে।
6. Android build-এর আগে Player Settings-এ Package Name `com.ridoyhasan.metrocity` ঠিক আছে কিনা দেখো এবং Android platform switch করো।

## গুরুত্বপূর্ণ
- এই starter-এ final 3D art, detailed vehicle models, character animations, weapon models, audio, polished UI, multiplayer/backend বা finished missions নেই।
- High-quality graphics-এর জন্য পরে optimized 3D assets, lighting, materials, LOD, occlusion এবং profiling লাগবে।
- GitHub workflow-এর জন্য Unity license secret লাগবে। Password/token কখনো chat-এ দেবে না।
