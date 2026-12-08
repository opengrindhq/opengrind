/**
 * @param {number[]} nums1
 * @param {number[]} nums2
 * @return {number}
 */
function smallestXorSum(nums1, nums2) {
    const n = nums1.length;
    const full = 1 << n;
    // best[mask]: the least XOR sum so far, pairing the nums2 values in mask with the first few nums1 values.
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
                const cost = best[mask] + (nums1[i] ^ nums2[j]);
                if (cost < best[nxt]) best[nxt] = cost;
            }
        }
    }
    return best[full - 1];
}
