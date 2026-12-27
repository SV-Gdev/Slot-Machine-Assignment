const fs = require("fs");
const path = require("path");

const ROOT = path.resolve(__dirname, "..");
const BUILD_SRC = path.join(ROOT, "Slot Machine Assignment", "Build");
const SOUNDS_SRC = path.join(ROOT, "Slot Machine Assignment", "Assets", "Sounds");
const DIST_DIR = path.join(ROOT, "dist");
const DIST_AUDIO_DIR = path.join(DIST_DIR, "audio");

const AUDIO_FILES = [
  "BG music.wav",
  "frustrated.mp3",
  "insufficient credits.mp3",
  "lever pull.mp3",
  "tap.mp3",
  "winning.mp3",
];

if (!fs.existsSync(BUILD_SRC)) {
  console.error("Missing Unity WebGL build folder:", BUILD_SRC);
  process.exit(1);
}

fs.rmSync(DIST_DIR, { recursive: true, force: true });
fs.mkdirSync(DIST_DIR, { recursive: true });
fs.cpSync(BUILD_SRC, DIST_DIR, { recursive: true });

if (fs.existsSync(SOUNDS_SRC)) {
  fs.mkdirSync(DIST_AUDIO_DIR, { recursive: true });
  for (const file of AUDIO_FILES) {
    const src = path.join(SOUNDS_SRC, file);
    if (fs.existsSync(src)) {
      fs.copyFileSync(src, path.join(DIST_AUDIO_DIR, file));
    }
  }
}

console.log("Prepared Vercel output directory at:", DIST_DIR);
