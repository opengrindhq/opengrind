/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function maxSumOfLengthK(nums, k) {
    const n = nums.length;
    if (k > n) return -1;
    const vals = [...new Set(nums)].sort((a, b) => a - b);
    const m = vals.length;
    const rankOf = new Map(vals.map((v, i) => [v, i + 1]));
    const trees = [null];
    for (let l = 1; l <= k; l++) trees.push(new Array(m + 1).fill(-Infinity));
    const query = (t, i) => {
        let best = -Infinity;
        for (; i > 0; i -= i & -i) best = Math.max(best, t[i]);
        return best;
    };
    const update = (t, i, val) => {
        for (; i <= m; i += i & -i) t[i] = Math.max(t[i], val);
    };
    for (const x of nums) {
        const r = rankOf.get(x);
        for (let l = k; l >= 1; l--) {
            let val;
            if (l === 1) {
                val = x;
            } else {
                const prev = query(trees[l - 1], r);
                if (prev === -Infinity) continue;
                val = prev + x;
            }
            update(trees[l], r, val);
        }
    }
    const ans = query(trees[k], m);
    return ans === -Infinity ? -1 : ans;
}
