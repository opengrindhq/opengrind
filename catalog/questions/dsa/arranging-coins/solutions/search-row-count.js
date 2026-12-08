/**
 * @param {number} n
 * @return {number}
 */
function arrangeCoins(n) {
    // The answer is at most 65,535 for these limits, so searching up to 100,000 always covers it.
    let low = 0, high = Math.min(n, 100000);
    while (low < high) {
        const mid = Math.floor((low + high + 1) / 2);
        if (mid * (mid + 1) / 2 <= n) {
            low = mid;
        } else {
            high = mid - 1;
        }
    }
    return low;
}
