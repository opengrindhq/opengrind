// Keys that belong to the app's menu, not to Excalidraw. Pure, so it is unit-tested.

/**
 * True for the app's own shortcuts: ⌘1 and ⌘2 (code, board), ⌃Tab and ⌃⇧Tab, ⌘⇧] and ⌘⇧[ (next
 * and previous), ⌘\ (layout), and ⌘[, Back, which works in a room too. The page
 * lets them pass untouched, so WebKit hands them back to AppKit and the menus act on them.
 *
 * Excalidraw binds ⌘⇧] and ⌘⇧[ (bring to front, send to back) and ⌘[ (send backward) itself and
 * would swallow them; those stay in its context menu and the selection's layer buttons. ⌘] stays
 * Excalidraw's bring forward: Forward rests in a room.
 *
 * Matched by `code`, the physical key, because ⇧ changes `key` ("]" becomes "}").
 */
export function isAppShortcut(event) {
  const { metaKey, ctrlKey, altKey, shiftKey, code } = event;
  if (altKey) return false;
  if (ctrlKey && !metaKey) return code === "Tab";
  if (!metaKey || ctrlKey) return false;
  if (!shiftKey) return code === "Digit1" || code === "Digit2" || code === "Backslash" || code === "BracketLeft";
  return code === "BracketLeft" || code === "BracketRight";
}
