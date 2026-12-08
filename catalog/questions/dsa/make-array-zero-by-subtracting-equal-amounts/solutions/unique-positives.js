function minimumOperations(nums) {
    const unique = new Set();
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] > 0) {
            unique.add(nums[i]);
        }
    }
    return unique.size;
}
