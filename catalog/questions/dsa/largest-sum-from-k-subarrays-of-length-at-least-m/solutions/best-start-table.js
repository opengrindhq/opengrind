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
    // Row i holds the best total of each count inside the first i elements. Only the last m + 1 rows are kept.
    const w = m + 1;
    const rows = [];
    for (let t = 0; t < w; t++) rows.push(new Array(k + 1).fill(NEG));
    rows[0][0] = 0;
    // best[j]: what the best start so far is worth to the j-th subarray.
    const best = new Array(k + 1).fill(NEG);
    for (let i = 1; i <= n; i++) {
        const s = i - m;
        const row = rows[(i - 1) % w].slice();
        for (let j = 1; j <= Math.min(k, Math.floor(i / m)); j++) {
            // Starting right after the first s elements has just become long enough.
            const before = rows[s % w][j - 1];
            const worth = before - pre[s];
            best[j] = Math.max(best[j], worth);
            const take = pre[i] + best[j];
            const skip = row[j];
            row[j] = Math.max(skip, take);
        }
        rows[i % w] = row;
    }
    return rows[n % w][k];
}
