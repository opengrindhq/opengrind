function repeatFlags(nums) {
    const n = nums.length;
    const after = new Array(n).fill('0');
    const before = new Array(n).fill('0');
    const later = new Set();
    for (let i = n - 1; i >= 0; i--) {
        if (later.has(nums[i])) after[i] = '1';
        later.add(nums[i]);
    }
    const earlier = new Set();
    for (let j = 0; j < n; j++) {
        if (earlier.has(nums[j])) before[j] = '1';
        earlier.add(nums[j]);
    }
    return [after.join(''), before.join('')];
}
