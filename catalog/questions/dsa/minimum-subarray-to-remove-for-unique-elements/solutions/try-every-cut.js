function minRemoval(nums) {
    const n = nums.length;
    let best = n;
    for (let p = 0; p <= n; p++) { // the front that stays is the first p values
        let j = p; // the back that stays starts at j
        // Move j right until the values that stay are all different.
        while (j <= n && new Set([...nums.slice(0, p), ...nums.slice(j)]).size < p + n - j) j++;
        if (j <= n) {
            const removed = j - p;
            best = Math.min(best, removed);
        }
    }
    return best;
}
