/**
 * @param {number} n
 * @return {number}
 */
function numberOfMatches(n) {
    // Only the champion is never sent home, so every other team leaves after one match.
    return n - 1;
}
