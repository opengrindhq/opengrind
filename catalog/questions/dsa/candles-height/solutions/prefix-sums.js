/**
 * @param {number} n
 * @param {number} k
 * @param {number[][]} queries
 * @return {number}
 */
function candlesHeight(n, k, queries) {
    const diff = new Array(n + 2).fill(0);
    for (const [left, right] of queries) {
        const past = right + 1;
        diff[left]++;
        diff[past]--;
    }
    const above = k + 1;
    const heights = new Array(n + 1).fill(0);
    // atK[i] and atK1[i] count candles 1..i whose height is k or k+1.
    const atK = new Array(n + 1).fill(0);
    const atK1 = new Array(n + 1).fill(0);
    let height = 0;
    for (let i = 1; i <= n; i++) {
        height += diff[i];
        heights[i] = height;
        atK[i] = atK[i - 1] + (height === k ? 1 : 0);
        atK1[i] = atK1[i - 1] + (height === above ? 1 : 0);
    }
    const total = atK[n];
    let best = 0;
    for (const [left, right] of queries) {
        const insideK = atK[right] - atK[left - 1];
        const insideK1 = atK1[right] - atK1[left - 1];
        const count = total - insideK + insideK1;
        best = Math.max(best, count);
    }
    return best;
}
