mergeInto(LibraryManager.library, {
  SlotTelemetry_PushEvent: function (jsonPtr) {
    var payload = UTF8ToString(jsonPtr);
    if (window.SlotGameTelemetry && typeof window.SlotGameTelemetry.pushEvent === "function") {
      try {
        window.SlotGameTelemetry.pushEvent(JSON.parse(payload));
      } catch (err) {
        console.warn("[SlotTelemetry] Failed to parse event payload:", err);
      }
    }
  },

  SlotTelemetry_SetState: function (jsonPtr) {
    var payload = UTF8ToString(jsonPtr);
    if (window.SlotGameTelemetry && typeof window.SlotGameTelemetry.setState === "function") {
      try {
        window.SlotGameTelemetry.setState(JSON.parse(payload));
      } catch (err) {
        console.warn("[SlotTelemetry] Failed to parse state payload:", err);
      }
    }
  }
});
