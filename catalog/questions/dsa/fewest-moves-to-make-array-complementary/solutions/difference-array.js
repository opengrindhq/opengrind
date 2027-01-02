/**
 * @param {number[]} nums
 * @param {number} limit
 * @return {number}
 */
function minMoves(nums, limit) {
    const n = nums.length, pairs = n / 2;
    // gain[t]: change in how many pairs can make total t with one move; exact[t]: pairs that make t now.
    const gain = new Array(2 * limit + 2).fill(0);
    const exact = new Array(2 * limit + 2).fill(0);
    for (let i = 0; i < pairs; i++) {
        const low = Math.min(nums[i], nums[n - 1 - i]), high = Math.max(nums[i], nums[n - 1 - i]);
        const now = low + high;
        const first = low + 1;      // the lowest total one move can make
        const last = high + limit;  // the highest
        gain[first]++;
        gain[last + 1]--;
        exact[now]++;
    }
    const most = 2 * pairs;  // two moves for every pair
    let best = most, reachable = 0;
    for (let total = 2; total <= 2 * limit; total++) {
        reachable += gain[total];
        // A pair that can make the total saves one move, and a pair that makes it now saves one more.
        const cost = most - reachable - exact[total];
        best = Math.min(best, cost);
    }
    return best;
}
