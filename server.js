const http = require("http");
const fs = require("fs");
const path = require("path");

const BUILD_DIR = path.resolve(__dirname, "Slot Machine Assignment", "Build");
const SOUNDS_DIR = path.resolve(__dirname, "Slot Machine Assignment", "Assets", "Sounds");
const DEFAULT_PORT = Number(process.env.PORT) || 8080;
const CASE_STUDY_PREFIX = "/projects/slot-game";

const ALLOWED_AUDIO_FILES = new Set([
  "BG music.wav",
  "frustrated.mp3",
  "insufficient credits.mp3",
  "lever pull.mp3",
  "tap.mp3",
  "winning.mp3",
]);

const MIME_TYPES = {
  ".html": "text/html; charset=utf-8",
  ".js": "application/javascript; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".wasm": "application/wasm",
  ".data": "application/octet-stream",
  ".json": "application/json; charset=utf-8",
  ".png": "image/png",
  ".jpg": "image/jpeg",
  ".jpeg": "image/jpeg",
  ".gif": "image/gif",
  ".svg": "image/svg+xml",
  ".ico": "image/x-icon",
  ".txt": "text/plain; charset=utf-8",
  ".mp3": "audio/mpeg",
  ".wav": "audio/wav",
};

const ENCODINGS = {
  ".br": "br",
  ".gz": "gzip",
};

function getContentHeaders(filePath) {
  const headers = {
    "Cache-Control": "no-cache",
  };

  let ext = path.extname(filePath).toLowerCase();
  if (ENCODINGS[ext]) {
    headers["Content-Encoding"] = ENCODINGS[ext];
    const withoutEncoding = filePath.slice(0, -ext.length);
    ext = path.extname(withoutEncoding).toLowerCase();
  }

  headers["Content-Type"] = MIME_TYPES[ext] || "application/octet-stream";
  return headers;
}

function serveFile(req, res, resolvedPath, rootDir) {
  if (!resolvedPath.startsWith(rootDir + path.sep) && resolvedPath !== rootDir) {
    res.writeHead(403, { "Content-Type": "text/plain; charset=utf-8" });
    res.end("Forbidden");
    return;
  }

  fs.stat(resolvedPath, (err, stats) => {
    if (err || !stats.isFile()) {
      res.writeHead(404, { "Content-Type": "text/plain; charset=utf-8" });
      res.end("Not Found");
      return;
    }

    const headers = getContentHeaders(resolvedPath);
    headers["Content-Length"] = stats.size;
    res.writeHead(200, headers);

    if (req.method === "HEAD") {
      res.end();
      return;
    }

    const stream = fs.createReadStream(resolvedPath);
    stream.on("error", () => {
      if (!res.headersSent) {
        res.writeHead(500, { "Content-Type": "text/plain; charset=utf-8" });
      }
      res.end("Internal Server Error");
    });
    stream.pipe(res);
  });
}

function handleRequest(req, res) {
  let urlPath;
  try {
    urlPath = decodeURIComponent((req.url || "/").split("?")[0]);
  } catch {
    res.writeHead(400, { "Content-Type": "text/plain; charset=utf-8" });
    res.end("Bad Request");
    return;
  }

  if (urlPath.startsWith(CASE_STUDY_PREFIX + "/")) {
    urlPath = urlPath.slice(CASE_STUDY_PREFIX.length);
  } else if (urlPath === CASE_STUDY_PREFIX) {
    urlPath = "/";
  }

  if (urlPath.startsWith("/audio/")) {
    const fileName = urlPath.slice("/audio/".length);
    if (!ALLOWED_AUDIO_FILES.has(fileName)) {
      res.writeHead(404, { "Content-Type": "text/plain; charset=utf-8" });
      res.end("Audio Not Found");
      return;
    }
    serveFile(req, res, path.resolve(SOUNDS_DIR, fileName), SOUNDS_DIR);
    return;
  }

  const relativePath = urlPath === "/" ? "index.html" : urlPath.replace(/^\/+/, "");
  serveFile(req, res, path.resolve(BUILD_DIR, relativePath), BUILD_DIR);
}

function startServer(port) {
  const server = http.createServer(handleRequest);

  server.on("error", (err) => {
    if (err.code === "EADDRINUSE" && !process.env.PORT) {
      startServer(port + 1);
      return;
    }
    console.error("Failed to start server:", err.message);
    process.exit(1);
  });

  server.listen(port, () => {
    console.log(`Unity WebGL showcase running at http://localhost:${port}/`);
    console.log(`Case-study route available at   http://localhost:${port}${CASE_STUDY_PREFIX}`);
    console.log(`Serving Build: ${BUILD_DIR}`);
  });
}

if (!fs.existsSync(BUILD_DIR)) {
  console.error(`WebGL Build directory not found: ${BUILD_DIR}`);
  process.exit(1);
}

startServer(DEFAULT_PORT);
