/**
 * @param {number[]} nums
 * @param {number} p
 * @return {number}
 */
function minSubarray(nums, p) {
    let total = 0;
    for (const x of nums) total += x;
    const target = total % p;
    if (target === 0) return 0;
    const n = nums.length;
    const lastSeen = new Map([[0, 0]]);
    let running = 0;
    let best = n;
    for (let j = 1; j <= n; j++) {
        running = (running + nums[j - 1]) % p;
        const wanted = (((running - target) % p) + p) % p;
        if (lastSeen.has(wanted) && j - lastSeen.get(wanted) < n) {
            best = Math.min(best, j - lastSeen.get(wanted));
        }
        lastSeen.set(running, j);
    }
    return best < n ? best : -1;
}
