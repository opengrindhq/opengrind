function findTargetSumWays(nums, target) {
    const total = nums.reduce((a, b) => a + b, 0);
    if (Math.abs(target) > total || (total + target) % 2 !== 0) return 0;
    const goal = (total + target) / 2;
    const ways = new Array(goal + 1).fill(0);
    ways[0] = 1;
    for (const x of nums) {
        // Going down keeps each number from being used twice. A zero doubles every entry.
        for (let s = goal; s >= x; s--) {
            ways[s] += ways[s - x];
        }
    }
    return ways[goal];
}
