function mostFrequent(nums, key) {
    const counts = new Map();
    for (let i = 0; i + 1 < nums.length; i++) {
        if (nums[i] === key) {
            counts.set(nums[i + 1], (counts.get(nums[i + 1]) || 0) + 1);
        }
    }
    let best = -1;
    let bestCount = 0;
    for (const [target, count] of counts) {
        if (count > bestCount) {
            bestCount = count;
            best = target;
        }
    }
    return best;
}
