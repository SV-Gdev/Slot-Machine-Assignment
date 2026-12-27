# Slot-Machine-Assignment

Unity Slot Machine project with a built WebGL release in `Slot Machine Assignment/Build`.

## Running the WebGL Game on Localhost

The WebGL build uses Brotli compression (`.br` files), so opening `index.html` directly from the filesystem (`file://`) or with a basic static server that does not set `Content-Encoding: br` will fail to load.

Use the included Node.js server (`server.js`), which serves `Slot Machine Assignment/Build` with the required `Content-Encoding: br` and `application/wasm` headers:

```bash
node server.js
```

Or:

```bash
npm start
```

On Windows, you can also double-click `run-webgl.bat`.

Then open **http://localhost:8080** in your browser (override the port with the `PORT` environment variable if needed).
