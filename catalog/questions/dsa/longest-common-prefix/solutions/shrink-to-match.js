/**
 * @param {string[]} strs
 * @return {string}
 */
function longestCommonPrefix(strs) {
    let prefix = strs[0];
    for (let row = 1; row < strs.length; row++) {
        const word = strs[row];
        // Cut one letter at a time until this word starts with the candidate.
        while (!word.startsWith(prefix)) {
            prefix = prefix.slice(0, -1);
        }
    }
    return prefix;
}
