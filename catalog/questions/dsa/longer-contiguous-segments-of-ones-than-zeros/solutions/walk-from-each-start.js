/**
 * @param {string} s
 * @return {boolean}
 */
function checkZeroOnes(s) {
    const longest = [0, 0];
    for (let start = 0; start < s.length; start++) {
        let end = start;
        while (end < s.length && s[end] === s[start]) {
            end++;
        }
        const length = end - start;
        const k = Number(s[start]);
        longest[k] = Math.max(longest[k], length);
    }
    return longest[1] > longest[0];
}
