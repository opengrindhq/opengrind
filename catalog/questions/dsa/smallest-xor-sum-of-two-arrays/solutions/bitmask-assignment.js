/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function smallestXorSum(nums1, nums2) {
    const n = nums1.length;
    const full = 1 << n;
    // best[mask]: the least XOR sum of pairing the first few nums1 values with exactly the nums2 values in mask.
    const INF = Number.MAX_SAFE_INTEGER;
    const best = new Array(full).fill(INF);
    best[0] = 0;
    for (let mask = 0; mask < full; mask++) {
        if (best[mask] === INF) continue;
        let i = 0;  // the next nums1 value to pair: the number of bits set in mask
        for (let m = mask; m; m &= m - 1) i++;
        if (i === n) continue;
        for (let j = 0; j < n; j++) {
            if (((mask >> j) & 1) === 0) {
                const nxt = mask | (1 << j);
                const added = nums1[i] ^ nums2[j];
                const cost = best[mask] + added;
                const held = best[nxt];
                const kept = Math.min(held, cost);
                best[nxt] = kept;
            }
        }
    }
    return best[full - 1];
}
