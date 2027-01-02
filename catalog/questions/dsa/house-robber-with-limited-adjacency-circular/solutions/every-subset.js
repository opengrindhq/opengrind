function maxCircularSum(nums) {
    const n = nums.length;
    let best = 0;
    for (let mask = 0; mask < 2 ** n; mask++) {
        let total = 0;
        let touching = 0; // chosen neighbours around the circle: one run of two gives 1, a run of three gives 2 or more
        for (let i = 0; i < n; i++) {
            if (mask >> i & 1) {
                total += nums[i];
                if (mask >> ((i + 1) % n) & 1) touching++;
            }
        }
        if (touching <= 1) best = Math.max(best, total);
    }
    return best;
}
