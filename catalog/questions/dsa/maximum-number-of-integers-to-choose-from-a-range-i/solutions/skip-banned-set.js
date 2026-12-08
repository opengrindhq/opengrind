/**
 * @param {number[]} banned
 * @param {number} n
 * @param {number} maxSum
 * @return {number}
 */
function maxCount(banned, n, maxSum) {
    const blocked = new Set(banned);
    let total = 0, count = 0;
    for (let x = 1; x <= n; x++) {
        if (blocked.has(x)) continue;
        // Every larger number is bigger still, so none of them fits either.
        if (total + x > maxSum) break;
        total += x;
        count++;
    }
    return count;
}
