/**
 * @param {number[]} banned
 * @param {number} n
 * @param {number} maxSum
 * @return {number}
 */
function maxCount(banned, n, maxSum) {
    let total = 0, count = 0;
    for (let x = 1; x <= n; x++) {
        if (banned.includes(x)) continue;
        if (total + x > maxSum) break;
        total += x;
        count++;
    }
    return count;
}
