/**
 * @param {number[]} nums
 * @return {number}
 */
function sumCounts(nums) {
    const MOD = 1000000007;
    const n = nums.length;
    let size = 1;
    while (size < n) size *= 2;
    const length = new Array(2 * size).fill(1);
    for (let v = size - 1; v >= 1; v--) length[v] = 2 * length[2 * v];
    const add = new Array(2 * size).fill(0);
    const s1 = new Array(2 * size).fill(0);
    const s2 = new Array(2 * size).fill(0);
    const last = new Map();
    let total = 0;
    const pull = (node) => {
        const a = add[node], c = s1[2 * node] + s1[2 * node + 1];
        s1[node] = a * length[node] + c;
        s2[node] = a * a * length[node] + 2 * a * c + s2[2 * node] + s2[2 * node + 1];
    };
    for (let r = 0; r < n; r++) {
        const start = (last.has(nums[r]) ? last.get(nums[r]) : -1) + 1;
        last.set(nums[r], r);
        let lo = start + size, hi = r + size + 1;
        const leftLeaf = lo, rightLeaf = hi - 1;
        while (lo < hi) {
            if (lo & 1) {
                s2[lo] += 2 * s1[lo] + length[lo];
                s1[lo] += length[lo];
                add[lo]++;
                lo++;
            }
            if (hi & 1) {
                hi--;
                s2[hi] += 2 * s1[hi] + length[hi];
                s1[hi] += length[hi];
                add[hi]++;
            }
            lo >>= 1;
            hi >>= 1;
        }
        let v = leftLeaf >> 1, w = rightLeaf >> 1;
        while (v > 0) {
            pull(v);
            if (w !== v) pull(w);
            v >>= 1;
            w >>= 1;
        }
        total = (total + s2[1]) % MOD;
    }
    return total;
}
