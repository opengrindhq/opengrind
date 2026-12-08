/**
 * @param {number} n
 * @param {number} k
 * @param {number[][]} queries
 * @return {number}
 */
function candlesHeight(n, k, queries) {
    const diff = new Array(n + 2).fill(0);
    for (const [left, right] of queries) {
        diff[left]++;
        diff[right + 1]--;
    }
    const atK = new Array(n + 1).fill(0);
    const atK1 = new Array(n + 1).fill(0);
    let height = 0;
    for (let i = 1; i <= n; i++) {
        height += diff[i];
        atK[i] = atK[i - 1] + (height === k ? 1 : 0);
        atK1[i] = atK1[i - 1] + (height === k + 1 ? 1 : 0);
    }
    let best = 0;
    for (const [left, right] of queries) {
        const insideK = atK[right] - atK[left - 1];
        const insideK1 = atK1[right] - atK1[left - 1];
        best = Math.max(best, atK[n] - insideK + insideK1);
    }
    return best;
}
