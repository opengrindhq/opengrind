/**
 * @param {string} s
 * @param {number} k
 * @return {string}
 */
function decodeAtIndex(s, k) {
    // The tape can be longer than 2^53, so lengths and positions are BigInts.
    let size = 0n;
    for (const ch of s) {
        size = ch >= "2" && ch <= "9" ? size * BigInt(ch) : size + 1n;
    }
    let t = BigInt(k) - 1n;
    for (let i = s.length - 1; i >= 0; i--) {
        const ch = s[i];
        if (ch >= "2" && ch <= "9") {
            size /= BigInt(ch);
            t %= size;
        } else {
            if (t === size - 1n) {
                return ch;
            }
            size -= 1n;
        }
    }
    return "";
}
