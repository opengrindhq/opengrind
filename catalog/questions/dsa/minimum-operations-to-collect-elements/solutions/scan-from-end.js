function minOperations(nums, k) {
    const needed = new Set();
    for (let v = 1; v <= k; v++) {
        needed.add(v);
    }
    let ops = 0;
    for (let i = nums.length - 1; i >= 0; i--) {
        const value = nums[i];
        ops++;
        needed.delete(value);
        if (needed.size === 0) {
            return ops;
        }
    }
    return ops;
}
