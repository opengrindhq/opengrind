/**
 * @param {number[]} profit
 * @param {number} low
 * @param {number} high
 * @return {number}
 */
function maxSumWithLengthBounds(profit, low, high) {
    const n = profit.length;
    const prefix = new Array(n + 1).fill(0);  // prefix[k]: the total of the first k days
    for (let k = 0; k < n; k++) prefix[k + 1] = prefix[k] + profit[k];
    const dq = new Array(n + 1).fill(0);  // the queue of starts is dq[head..tail - 1]
    let head = 0, tail = 0;
    let best = -Infinity;
    for (let j = low; j <= n; j++) {
        const i = j - low;
        while (tail > head && prefix[dq[tail - 1]] >= prefix[i]) tail--;  // beaten: start i is newer, and its total is no bigger
        dq[tail++] = i;
        const oldest = j - high;
        while (dq[head] < oldest) head++;  // its run would be too long from now on
        const front = dq[head];
        const length = j - front;  // the run's length, always from low to high
        const total = prefix[j] - prefix[front];
        best = Math.max(best, total);
    }
    return best;
}
