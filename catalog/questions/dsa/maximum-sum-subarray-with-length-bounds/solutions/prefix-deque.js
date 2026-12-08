/**
 * @param {number[]} profit
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function maxSumWithLengthBounds(profit, low, high) {
    const n = profit.length;
    const prefix = new Array(n + 1).fill(0);
    for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
    const dq = new Array(n + 1).fill(0);
    let head = 0, tail = 0;
    let best = -Infinity;
    for (let j = low; j <= n; j++) {
        const i = j - low;
        while (tail > head && prefix[dq[tail - 1]] >= prefix[i]) tail--;
        dq[tail++] = i;
        while (dq[head] < j - high) head++;
        best = Math.max(best, prefix[j] - prefix[dq[head]]);
    }
    return best;
}
