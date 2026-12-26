/**
 * @param {string} s
 * @return {number[]}
 */
function findPermutation(s) {
    const n = s.length + 1;
    const result = [];
    let held = [];
    for (let i = 0; i < n; i++) {
        const number = i + 1;
        // The newest number goes to the front, so the list always falls. Every held number moves along one place.
        held.unshift(number);
        if (i === n - 1 || s[i] === "I") {
            // A rise, or the end of the pattern, lets the list be written from its front.
            for (const value of held) {
                result.push(value);
            }
            held = [];
        }
    }
    return result;
}
