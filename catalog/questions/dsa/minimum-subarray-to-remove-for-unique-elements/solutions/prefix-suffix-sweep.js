function minRemoval(nums) {
    const n = nums.length;
    const last = new Map();
    for (let i = 0; i < n; i++) last.set(nums[i], i);
    let start = n;
    const seen = new Set();
    while (start > 0 && !seen.has(nums[start - 1])) {
        start--;
        seen.add(nums[start]);
    }
    let best = start;
    let required = 0;
    seen.clear();
    for (let p = 1; p <= n; p++) {
        const v = nums[p - 1];
        if (seen.has(v)) break;
        seen.add(v);
        required = Math.max(required, last.get(v) + 1);
        const j = Math.max(start, required, p);
        best = Math.min(best, j - p);
    }
    return best;
}
