/**
 * @param {string} s
 * @return {number[]}
 */
function findPermutation(s) {
    const n = s.length + 1;
    const result = [];
    const held = [];
    for (let i = 0; i < n; i++) {
        held.push(i + 1);
        // A rise, or the end of the pattern, releases everything held so far, last one first.
        if (i === n - 1 || s[i] === "I") {
            while (held.length > 0) {
                result.push(held.pop());
            }
        }
    }
    return result;
}
