function minimumOperations(nums) {
    const distinctPositives = new Set();
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] > 0) {
            distinctPositives.add(nums[i]);
        }
    }
    return distinctPositives.size;
}
