function maxRotateFunction(nums) {
    const n = nums.length;
    let total = 0, value = 0;
    for (let i = 0; i < n; i++) {
        total += nums[i];
        value += i * nums[i];
    }
    let best = value;
    for (let k = 1; k < n; k++) {
        const last = n - k;  // the element at the end now, which moves to the front
        const moved = nums[last];
        // Count every element once more, then take away all n copies of the one that moves to index 0.
        value += total - n * moved;
        best = Math.max(best, value);
    }
    return best;
}
