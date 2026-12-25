/**
 * @param {number} n
 * @return {number}
 */
function numberOfMatches(n) {
    // Every match puts its loser out, and only the champion stays.
    return n - 1;
}
