const http = require("http");
const fs = require("fs");
const path = require("path");

const BUILD_DIR = path.resolve(__dirname, "Slot Machine Assignment", "Build");
const DEFAULT_PORT = Number(process.env.PORT) || 8080;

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
  ".symbols.json": "application/json; charset=utf-8",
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

function handleRequest(req, res) {
  let urlPath;
  try {
    urlPath = decodeURIComponent((req.url || "/").split("?")[0]);
  } catch {
    res.writeHead(400, { "Content-Type": "text/plain; charset=utf-8" });
    res.end("Bad Request");
    return;
  }
  const relativePath = urlPath === "/" ? "index.html" : urlPath.replace(/^\/+/, "");
  const resolvedPath = path.resolve(BUILD_DIR, relativePath);

  if (!resolvedPath.startsWith(BUILD_DIR + path.sep) && resolvedPath !== BUILD_DIR) {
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
    console.log(`Unity WebGL server running at http://localhost:${port}`);
    console.log(`Serving: ${BUILD_DIR}`);
  });
}

if (!fs.existsSync(BUILD_DIR)) {
  console.error(`WebGL Build directory not found: ${BUILD_DIR}`);
  process.exit(1);
}

startServer(DEFAULT_PORT);
