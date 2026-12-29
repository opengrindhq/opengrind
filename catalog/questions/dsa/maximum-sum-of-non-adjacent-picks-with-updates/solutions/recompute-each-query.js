function bestPicksSumAfterUpdates(nums, queries) {
    const MOD = 1000000007;
    let total = 0;
    for (const [pos, value] of queries) {
        nums[pos] = value;
        // Walk the whole array again after each update. take: best sum that picks the last element seen;
        // skip: best sum that does not (the empty choice gives 0).
        let take = -Infinity, skip = 0;
        for (const v of nums) {
            [take, skip] = [skip + v, Math.max(take, skip)];
        }
        const best = Math.max(take, skip);
        total = (total + best) % MOD;
    }
    return total;
}
