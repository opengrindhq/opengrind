/**
 * @param {string[]} strs
 * @return {string}
 */
function longestCommonPrefix(strs) {
    const first = strs[0];
    for (let i = 0; i < first.length; i++) {
        const letter = first[i];
        for (let row = 0; row < strs.length; row++) {
            const word = strs[row];
            // This word has ended, or it has another letter here: no longer answer can work.
            if (i >= word.length || word[i] !== letter) {
                return first.slice(0, i);
            }
        }
    }
    return first;
}
