function minOperations(nums, k) {
    const collected = [];
    let ops = 0;
    for (let i = nums.length - 1; i >= 0; i--) {
        collected.push(nums[i]);
        ops++;
        // Start over: look through the whole collection for every value from 1 to k.
        const missing = [];
        for (let wanted = 1; wanted <= k; wanted++) {
            if (!collected.includes(wanted)) {
                missing.push(wanted);
            }
        }
        if (missing.length === 0) {
            return ops;
        }
    }
    return ops;
}
