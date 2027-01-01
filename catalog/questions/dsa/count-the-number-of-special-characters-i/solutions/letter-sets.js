/**
 * @param {string} word
 * @return {number}
 */
function numberOfSpecialChars(word) {
    const lowers = new Set();
    const uppers = new Set();
    for (const c of word) {
        if (c === c.toLowerCase()) {
            lowers.add(c);
        } else {
            uppers.add(c.toLowerCase());
        }
    }
    let count = 0;
    for (const c of lowers) {
        if (uppers.has(c)) count++;
    }
    return count;
}
