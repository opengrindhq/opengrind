/**
 * @param {string} s
 * @return {string[]}
 */
function duplicateCharacters(s) {
    const result = [];
    const n = s.length;
    for (let i = 0; i < n; i++) {
        let count = 0;
        let first = true;
        for (let j = 0; j < n; j++) {
            if (s[j] === s[i]) {
                count++;
                if (j < i) first = false;
            }
        }
        if (first && count > 1) result.push(s[i] + " " + count);
    }
    return result;
}
