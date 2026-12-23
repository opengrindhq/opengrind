function findTargetSumWays(nums, target) {
    const total = nums.reduce((a, b) => a + b, 0);
    if (Math.abs(target) > total || (total + target) % 2 !== 0) return 0;
    const goal = (total + target) / 2;
    const ways = new Array(goal + 1).fill(0);
    ways[0] = 1;
    for (const x of nums) {
        // Going down, ways[rest] has not counted this x yet, so x is used at most once.
        for (let s = goal; s >= x; s--) {
            const rest = s - x;
            const skip = ways[s];     // x goes on the minus side
            const take = ways[rest];  // x goes on the plus side
            ways[s] = skip + take;
        }
    }
    return ways[goal];
}
