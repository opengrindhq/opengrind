/**
 * @param {number[]} nums
 * @param {number} p
 * @return {number}
 */
function minSubarray(nums, p) {
    const n = nums.length;
    let total = 0;
    for (const x of nums) total += x;
    const extra = total % p; // how far the total is past a multiple of p
    if (extra === 0) return 0;
    // remainder -> the latest position a run can start at with that remainder before it
    const lastSeen = new Map([[0, 0]]);
    let running = 0;
    let best = n;
    for (let j = 1; j <= n; j++) {
        const x = nums[j - 1];
        running = (running + x) % p;
        const wanted = (running - extra + p) % p; // + p keeps it from going negative
        const start = lastSeen.has(wanted) ? lastSeen.get(wanted) : -1;
        if (start >= 0) {
            const length = j - start;
            if (length < n) best = Math.min(best, length);
        }
        lastSeen.set(running, j);
    }
    return best < n ? best : -1;
}
