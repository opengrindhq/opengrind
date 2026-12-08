function minOperations(nums, k) {
    const needed = new Set();
    for (let v = 1; v <= k; v++) {
        needed.add(v);
    }
    let ops = 0;
    for (let i = nums.length - 1; i >= 0; i--) {
        ops++;
        needed.delete(nums[i]);
        if (needed.size === 0) {
            return ops;
        }
    }
    return ops;
}
