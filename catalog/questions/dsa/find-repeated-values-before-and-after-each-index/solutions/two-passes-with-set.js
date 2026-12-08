function repeatFlags(nums) {
    const n = nums.length;
    const after = new Array(n).fill('0');
    const before = new Array(n).fill('0');
    const seen = new Set();
    for (let i = n - 1; i >= 0; i--) {
        if (seen.has(nums[i])) after[i] = '1';
        seen.add(nums[i]);
    }
    seen.clear();
    for (let i = 0; i < n; i++) {
        if (seen.has(nums[i])) before[i] = '1';
        seen.add(nums[i]);
    }
    return [after.join(''), before.join('')];
}
