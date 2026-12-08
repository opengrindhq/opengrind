function minimumIndex(nums) {
    const n = nums.length;
    // Only one value can dominate both halves, and it must dominate the whole list, so find that value first.
    const total = new Map();
    for (const v of nums) total.set(v, (total.get(v) || 0) + 1);
    let x = nums[0], countX = 0;
    for (const [v, c] of total) {
        if (c > countX) {
            x = v;
            countX = c;
        }
    }
    let left = 0;
    for (let i = 0; i < n - 1; i++) {
        if (nums[i] === x) left++;
        const right = countX - left;
        if (2 * left > i + 1 && 2 * right > n - 1 - i) return i;
    }
    return -1;
}
