function minOperations(nums, k) {
    const greaterVals = new Set();
    for (let i = 0; i < nums.length; i++) {
        const x = nums[i];
        if (x < k) {
            return -1;
        }
        if (x > k) {
            greaterVals.add(x);
        }
    }
    return greaterVals.size;
}
