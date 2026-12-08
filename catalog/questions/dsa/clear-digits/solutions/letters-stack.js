/**
 * @param {string} s
 * @return {string}
 */
function clearDigits(s) {
    const standing = [];
    for (const ch of s) {
        if (ch >= '0' && ch <= '9') {
            standing.pop();
        } else {
            standing.push(ch);
        }
    }
    return standing.join('');
}
