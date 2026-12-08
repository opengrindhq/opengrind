function maxRotateFunction(nums) {
    const n = nums.length;
    let total = 0, value = 0;
    for (let i = 0; i < n; i++) {
        total += nums[i];
        value += i * nums[i];
    }
    let best = value;
    // One rotation adds the total to the value, and takes back n times the element that moves to the front.
    for (let k = 1; k < n; k++) {
        value += total - n * nums[n - k];
        best = Math.max(best, value);
    }
    return best;
}
