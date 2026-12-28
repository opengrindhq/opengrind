function canSplitAfterRemoval(nums) {
    const n = nums.length;
    const pre = new Array(n + 1).fill(0); // pre[s]: the sum of the first s values
    for (let i = 0; i < n; i++) pre[i + 1] = pre[i] + nums[i];
    const total = pre[n];
    // A cut at s has s values of nums on its left.
    const first = new Map(), last = new Map();
    for (let s = 1; s <= n - 2; s++) if (!first.has(pre[s])) first.set(pre[s], s);
    for (let c = 2; c <= n - 1; c++) last.set(pre[c], c);
    for (let r = 0; r < n; r++) {
        const x = nums[r];
        const rest = total - x;
        const odd = rest % 2 !== 0;
        if (odd) continue;
        const half = rest / 2;
        const withX = half + x; // the running total at a cut after x still counts x
        const late = last.get(withX) ?? 0; // 0: no such cut
        const early = first.get(half) ?? n; // n: no such cut
        if (late > r || early <= r) return true;
    }
    return false;
}
