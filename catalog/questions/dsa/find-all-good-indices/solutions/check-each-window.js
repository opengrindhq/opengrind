function goodIndices(nums, k) {
    const n = nums.length;
    const out = [];
    for (let i = k; i < n - k; i++) {
        // The k values before i: no value may be higher than the one before it.
        let leftOk = true;
        for (let p = i - k + 1; p < i; p++) {
            if (nums[p - 1] < nums[p]) {
                leftOk = false;
                break;
            }
        }
        // The k values after i: no value may be lower than the one before it.
        let rightOk = true;
        for (let q = i + 2; q <= i + k; q++) {
            if (nums[q - 1] > nums[q]) {
                rightOk = false;
                break;
            }
        }
        if (leftOk && rightOk) out.push(i);
    }
    return out;
}
