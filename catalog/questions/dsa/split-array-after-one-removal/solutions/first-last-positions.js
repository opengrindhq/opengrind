function canSplitAfterRemoval(nums) {
    const n = nums.length;
    const pre = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
    const total = pre[n];
    const first = new Map(), last = new Map();
    for (let s = 1; s <= n - 2; s++) if (!first.has(pre[s])) first.set(pre[s], s);
    for (let s = 2; s <= n - 1; s++) last.set(pre[s], s);
    for (let r = 0; r < n; r++) {
        const x = nums[r];
        if ((total + x) % 2 === 0) {
            const s = last.get((total + x) / 2);
            if (s !== undefined && s > r) return true;
        }
        if ((total - x) % 2 === 0) {
            const s = first.get((total - x) / 2);
            if (s !== undefined && s <= r) return true;
        }
    }
    return false;
}
