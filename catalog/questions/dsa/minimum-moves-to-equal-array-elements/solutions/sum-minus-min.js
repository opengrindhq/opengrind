function minMoves(nums) {
    let lowest = nums[0];
    let total = nums[0];
    for (let i = 1; i < nums.length; i++) {
        lowest = Math.min(lowest, nums[i]);
        total += nums[i];
    }
    // what the total would be with every element at the smallest value
    const base = nums.length * lowest;
    const moves = total - base;
    return moves;
}
