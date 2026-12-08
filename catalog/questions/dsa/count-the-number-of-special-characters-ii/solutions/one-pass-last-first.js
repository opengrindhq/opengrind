/**
 * @param {string} word
 * @return {number}
 */
function numberOfSpecialChars(word) {
    const lastLower = new Array(26).fill(-1);
    const firstUpper = new Array(26).fill(-1);
    for (let i = 0; i < word.length; i++) {
        const code = word.charCodeAt(i);
        if (code >= 97) {
            lastLower[code - 97] = i;
        } else if (firstUpper[code - 65] === -1) {
            firstUpper[code - 65] = i;
        }
    }
    let count = 0;
    for (let c = 0; c < 26; c++) {
        if (lastLower[c] !== -1 && firstUpper[c] !== -1 && lastLower[c] < firstUpper[c]) count++;
    }
    return count;
}
