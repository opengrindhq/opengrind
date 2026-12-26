function minimumIndex(nums) {
    const n = nums.length;
    // Only one value can dominate both parts: the one that dominates the whole list. So find it first.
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
        const leftSize = i + 1;
        const rightSize = n - leftSize;
        const leftOk = 2 * left > leftSize;
        const rightOk = 2 * right > rightSize;
        if (leftOk && rightOk) return i;
    }
    return -1;
}
