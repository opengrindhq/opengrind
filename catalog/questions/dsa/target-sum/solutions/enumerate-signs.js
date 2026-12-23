function findTargetSumWays(nums, target) {
    function walk(i, running) {
        if (i === nums.length) return running === target ? 1 : 0;
        const plus = walk(i + 1, running + nums[i]);
        const minus = walk(i + 1, running - nums[i]);
        const count = plus + minus;
        return count;
    }

    return walk(0, 0);
}
