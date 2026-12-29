/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number}
 */
function minIncrementOperations(nums, k) {
    const n = nums.length;
    // best[i]: the least total when entry i is picked and every run of three before it already has a pick.
    // Picking an entry means raising it to exactly k, or leaving it alone if it is there already.
    const best = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        const cost = Math.max(0, k - nums[i]);
        let total;
        if (i <= 2) {
            total = cost; // no run of three fits before i, so no earlier pick is needed
        } else {
            const cheapest = Math.min(best[i - 3], best[i - 2], best[i - 1]);
            total = cheapest + cost;
        }
        best[i] = total;
    }
    // The last run of three needs a pick too, so the last pick is in one of the last three places.
    const answer = Math.min(best[n - 3], best[n - 2], best[n - 1]);
    return answer;
}
