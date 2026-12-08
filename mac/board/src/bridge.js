// The one place that knows how messages leave the page (the editor's bridge, unchanged).

/** Name of the WKScriptMessageHandler the app registers. */
export const HANDLER_NAME = "opengrind";

/** DOM event every message is also dispatched as, so the page works in a plain browser. */
export const MESSAGE_EVENT = "opengrind:message";

/**
 * Returns a function that delivers a message to Swift through
 * `window.webkit.messageHandlers.opengrind` when the page runs inside the app's WKWebView,
 * and always dispatches it as an `opengrind:message` CustomEvent on `target`. The event is
 * what tests and a plain browser listen to; in the app nobody listens and it costs nothing.
 *
 * @param {object} target Usually `window`.
 * @returns {(message: object) => void}
 */
export function createPoster(target) {
  return (message) => {
    const handler = target.webkit?.messageHandlers?.[HANDLER_NAME];
    if (handler) handler.postMessage(message);
    target.dispatchEvent?.(new CustomEvent(MESSAGE_EVENT, { detail: message }));
  };
}
