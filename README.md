# Doppel Gamer

![Doppel Gamer logo](Assets/Textures/UI/logo.png)

A two-player party game made in 24 hours at **Bath Hack 2025**. Each player creates a "doppel" of themselves: the game photographs your face for a Mii-style character and records your voice to clone it. Then two doppels face off in a Wii Remote dance battle, trash-talking each other in their owners' voices.

## How it works

- **Face capture:** the webcam takes a photo, and MediaPipe face landmarks (via OpenCV) crop the head and pad it to the texture size of the 3D Mii model. The model has separate materials for the head, T-shirt and trousers.
- **Voice cloning:** you record yourself reading one phrase. [Spark-TTS 0.5B](https://huggingface.co/SparkAudio/Spark-TTS-0.5B) uses it as a zero-shot voice prompt to generate the trash-talk lines in `Assets/StreamingAssets/insults.json` in your voice.
- **Doppel Dance:** a DDR-style rhythm game. Arrows scroll up the screen and you hit them on the Wii Remote's D-pad, scoring Perfect, Good or Miss. Both doppels dance on stage, the dance changes every 14 seconds, and the higher score wins.
- **Wii Remotes** connect through [Unity-Wiimote](https://github.com/Flafla2/Unity-Wiimote) (HIDAPI).

## Built with

Unity 6 (6000.0.45f1) and C# · Python · MediaPipe · OpenCV · Spark-TTS (PyTorch) · Unity-Wiimote · NAudio

## Running it

It runs on Windows, macOS or Linux. You will need Unity 6000.0.45f1, Python 3.10–3.12, a webcam, a microphone and a Wii Remote paired over Bluetooth.

Unity starts Python through a small launcher: `run_python.bat` on Windows (which uses the `py` launcher) and `run_python.sh` on macOS and Linux (which uses the `python3` your shell finds). To use a specific Python, such as a virtual environment, set `DOPPEL_PYTHON` to its path in the environment Unity starts from (on a Mac, open Unity Hub from a terminal where it is set).

1. Clone the repo with Git LFS installed, so the voice model weights (about 3.9 GB) come down with it:
   ```bash
   git lfs install
   git clone https://github.com/T-Agarwal245/doppelgamer.git
   ```
   Without LFS, download the weights instead by running `python install_model.py` in `Assets/StreamingAssets/tts_server`.
2. Install the Python packages:
   ```bash
   pip install -r Assets/StreamingAssets/tts_server/requirements.txt
   pip install opencv-python mediapipe numpy
   ```
3. Open the project in Unity, open `Assets/Scenes/startMenu.unity` and press Play.

Voice generation uses an Apple Silicon or NVIDIA GPU if one is available, and the CPU otherwise, so creating a new player's voice lines can take a few minutes. If voice generation fails, the game still runs; the doppels just stay quiet.

## Team

A team project by Ben Rall, Tanmay Agarwal, Harry Crane and Helen Slater, built together over the weekend of the hackathon.

## Privacy

This repository intentionally contains no bundled player photos, voice-reference recordings or generated player speech. New player photos, voice recordings, names, and generated speech are saved locally in Unity's `Application.persistentDataPath` when you create a character. Get consent before capturing another person's face or voice. To remove local player data, close the game and delete its `playerdata` folder and temporary `face.png`, `icon.png`, `material.png`, and `recorded_audio.wav` files from that application data directory. Never commit these files or copy them into the project.

Forked from the original hackathon repo, [benjaminrall/bath-hack-2025](https://github.com/benjaminrall/bath-hack-2025). Released under the [MIT License](LICENSE).
