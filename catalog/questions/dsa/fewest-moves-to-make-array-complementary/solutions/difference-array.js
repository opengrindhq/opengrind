/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number}
 */
function minMoves(nums, limit) {
    const n = nums.length, pairs = n / 2;
    // gain[t]: change in how many pairs can reach total t with one move; exact[t]: pairs already at t.
    const gain = new Array(2 * limit + 2).fill(0);
    const exact = new Array(2 * limit + 2).fill(0);
    for (let i = 0; i < pairs; i++) {
        const a = nums[i], b = nums[n - 1 - i];
        gain[Math.min(a, b) + 1]++;
        gain[Math.max(a, b) + limit + 1]--;
        exact[a + b]++;
    }
    let best = 2 * pairs, reachable = 0;
    for (let total = 2; total <= 2 * limit; total++) {
        reachable += gain[total];
        best = Math.min(best, 2 * pairs - reachable - exact[total]);
    }
    return best;
}
