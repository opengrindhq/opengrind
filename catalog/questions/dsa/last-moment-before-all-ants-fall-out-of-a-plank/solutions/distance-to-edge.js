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
        last = Math.max(last, x);
    }
    for (const x of right) {
        last = Math.max(last, n - x);
    }
    return last;
}
