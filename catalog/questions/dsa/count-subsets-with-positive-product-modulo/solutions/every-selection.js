function countPositiveSubsets(nums, k) {
    const MOD = 1000000007;
    const n = nums.length;
    // left values are still to pick, all from position start onwards.
    const choose = (start, left, sign) => {
        if (left === 0) return sign > 0 ? 1 : 0;
        let ways = 0;
        for (let i = start; i < n - left + 1; i++) { // leave enough values for the rest
            const value = nums[i];
            if (value === 0) continue; // the product would be zero whatever else is picked
            const nextSign = value > 0 ? sign : -sign;
            ways += choose(i + 1, left - 1, nextSign);
        }
        return ways % MOD;
    };
    return choose(0, k, 1);
}
