/**
 * @param {string} s
 * @param {string[]} words
 * @return {boolean}
 */
function isPrefixString(s, words) {
    let pos = 0;
    for (const word of words) {
        if (!s.startsWith(word, pos)) {
            return false;
        }
        pos += word.length;
        if (pos === s.length) {
            return true;
        }
    }
    return false;
}
