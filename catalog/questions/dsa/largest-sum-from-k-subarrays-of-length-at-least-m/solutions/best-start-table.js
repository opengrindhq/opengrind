/**
 * @param {number[]} nums
 * @param {number} k
 * @param {number} m
 * @return {number}
 */
function maxSum(nums, k, m) {
    const n = nums.length;
    const NEG = -1e18;
    const pre = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
    const w = m + 1;
    const rows = [];
    for (let t = 0; t < w; t++) rows.push(new Array(k + 1).fill(NEG));
    rows[0][0] = 0;
    const best = new Array(k + 1).fill(NEG);
    for (let i = 1; i <= n; i++) {
        const s = i - m;
        if (s >= 0) {
            for (let j = 1; j <= Math.min(k, Math.floor(s / m) + 1); j++) {
                best[j] = Math.max(best[j], rows[s % w][j - 1] - pre[s]);
            }
        }
        const row = rows[(i - 1) % w].slice();
        for (let j = 1; j <= Math.min(k, Math.floor(i / m)); j++) {
            row[j] = Math.max(row[j], pre[i] + best[j]);
        }
        rows[i % w] = row;
    }
    return rows[n % w][k];
}
