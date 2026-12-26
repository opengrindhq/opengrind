/**
 * @param {string} s
 * @return {number[]}
 */
function findPermutation(s) {
    const n = s.length + 1;
    const result = [];
    const held = [];
    for (let i = 0; i < n; i++) {
        const number = i + 1;
        held.push(number);
        // A rise, or the end of the pattern, empties the pile: the newest number comes off first.
        if (i === n - 1 || s[i] === "I") {
            while (held.length > 0) {
                result.push(held.pop());
            }
        }
    }
    return result;
}
