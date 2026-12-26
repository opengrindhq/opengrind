/**
 * @param {string} key
 * @param {string} message
 * @return {string}
 */
function decodeMessage(key, message) {
    const plainOf = new Map();
    for (const keyCh of key) {
        // Only the first appearance of a letter gets a plain letter. Repeats and spaces get none.
        if (keyCh !== " " && !plainOf.has(keyCh)) {
            plainOf.set(keyCh, String.fromCharCode(97 + plainOf.size));
        }
    }
    let decoded = "";
    for (const ch of message) {
        decoded += plainOf.has(ch) ? plainOf.get(ch) : ch;
    }
    return decoded;
}
