function minMoves(nums) {
    let total = 0;
    let lowest = Infinity;
    for (const x of nums) {
        total += x;
        lowest = Math.min(lowest, x);
    }
    return total - nums.length * lowest;
}
