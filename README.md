# DataVerse AI
Explore monthly orders as a 3D chart. This Unity prototype uses a small offline linear regression model. Codex helped write the code and tests. No API key or remote inference is needed.

## Quick demo
Open preview.html locally in a modern browser. Select a month or load a CSV (up to 4 KB). Use Month,Orders as the header and 3 to 12 consecutive months in order, unique short alphanumeric labels and nonnegative whole numbers. No quoted fields. Files stay local. The preview is a separate web demo.

## Unity
Copy Assets into a fresh Built-In 3D project with a lit scene, a tagged MainCamera and a directional light. The script starts on Play. Hover on a bar for 0.35 seconds. In stereo the camera forward ray selects bars. With an XR rig, keep one tagged tracked camera. Edit Assets/Resources/Orders.csv before Play to replace sample data.
The model fits orders against row index by least squares and clips a negative estimate to zero. It ignores seasonality. The fictional sample averages 200 and predicts 308 for July. This is a demonstration, not business advice.

## Verification
From the repository root in PowerShell run ./Tests/test.ps1 and node Tests/browser.cjs. These check the models and input handling. Unity and PICO runtime tests are outstanding. PICO SDK setup, Android packaging and real emulator footage are required before submission.
