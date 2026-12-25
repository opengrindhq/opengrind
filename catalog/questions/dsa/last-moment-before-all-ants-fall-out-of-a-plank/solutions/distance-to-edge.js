/**
 * @param {number} n
 * @param {number[]} left
 * @param {number[]} right
 * @return {number}
 */
function getLastMoment(n, left, right) {
    // Each ant falls at its own distance from the end it walks towards.
    let last = 0;
    for (const x of left) {
        const fall = x;
        last = Math.max(last, fall);
    }
    for (const x of right) {
        const fall = n - x;
        last = Math.max(last, fall);
    }
    return last;
}
