function minRemoval(nums) {
    const n = nums.length;
    const last = new Map(); // value -> the last position it appears at
    for (let i = 0; i < n; i++) last.set(nums[i], i);
    let start = n;
    const seen = new Set();
    while (start > 0 && !seen.has(nums[start - 1])) {
        start--;
        seen.add(nums[start]);
    }
    // nums[start..] is the longest back with no repeat. Cutting everything before it works.
    let best = start;
    let j = start; // the back that stays starts at j
    let required = 0;
    seen.clear();
    for (let p = 1; p <= n; p++) {
        const v = nums[p - 1]; // the front that stays is the first p values
        if (seen.has(v)) break;
        seen.add(v);
        const lastCopy = last.get(v);
        required = Math.max(required, lastCopy + 1); // the back must start past every copy of a front value
        j = Math.max(start, required, p);
        const removed = j - p;
        best = Math.min(best, removed);
    }
    return best;
}
