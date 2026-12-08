// The editor's key bindings. Pure, so it is unit-tested.

import { closeBracketsKeymap } from "@codemirror/autocomplete";
import { defaultKeymap, historyKeymap, indentWithTab } from "@codemirror/commands";
import { searchKeymap } from "@codemirror/search";

/**
 * Keys the app's menu owns, taken out of CodeMirror's defaults. ⌘[ is Back, in a room too
 *: CodeMirror would stop the event for its "indent less", and WebKit would never
 * hand it back to AppKit. Tab and ⇧Tab indent and outdent instead. ⌘] stays "indent more":
 * Forward rests in a room, so the key would only beep.
 */
export const APP_KEYS = new Set(["Mod-["]);

/** CodeMirror's usual bindings, without the app's own keys. */
export function editorBindings() {
  return [...closeBracketsKeymap, ...defaultKeymap, ...searchKeymap, ...historyKeymap, indentWithTab].filter(
    (binding) => !APP_KEYS.has(binding.key) && !APP_KEYS.has(binding.mac),
  );
}
