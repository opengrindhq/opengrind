// Entry point of the standalone Resources/Editor/scrollbars.js, which the app injects into
// its web views (WebScrollbars.swift). Its options come from `window.opengrindScrollbars`, set by
// a script injected just before it in the same content world.

import { installScrollbars } from "./scrollbars.js";

installScrollbars(window, window.opengrindScrollbars ?? {});
