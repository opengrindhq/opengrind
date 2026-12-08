/**
 * @param {number} n
 * @param {number} k
 * @return {number}
 */
function minChanges(n, k) {
    // Every 1 bit of k must already be a 1 bit of n, since a change can only turn a bit off.
    if ((n & k) !== k) {
        return -1;
    }
    let diff = n ^ k;
    let count = 0;
    while (diff !== 0) {
        diff &= diff - 1;
        count++;
    }
    return count;
}
