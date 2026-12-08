/**
 * @param {string} key
 * @param {string} message
 * @return {string}
 */
function decodeMessage(key, message) {
    const plainOf = new Map();
    for (const ch of key) {
        // Only the first appearance of a letter sets its place. Spaces take no place.
        if (ch !== " " && !plainOf.has(ch)) {
            plainOf.set(ch, String.fromCharCode(97 + plainOf.size));
        }
    }
    let out = "";
    for (const ch of message) {
        out += plainOf.has(ch) ? plainOf.get(ch) : ch;
    }
    return out;
}
