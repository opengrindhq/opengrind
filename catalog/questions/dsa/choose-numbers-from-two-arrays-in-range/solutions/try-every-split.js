function countBalancedWays(nums1, nums2) {
    const MOD = 1000000007;
    const n = nums1.length;

    // The good splits that take the choices so far and go on to index i or further.
    function extend(i, diff) {
        if (i === n) return 0;
        let good = 0;
        for (const change of [nums1[i], -nums2[i]]) {
            const after = diff + change;  // nums1's side less nums2's side
            if (after === 0) good += 1;
            good = (good + extend(i + 1, after)) % MOD;
        }
        return good;
    }

    let total = 0;
    for (let start = 0; start < n; start++) {
        const found = extend(start, 0);
        const tally = total + found;
        total = tally % MOD;
    }
    return total;
}
