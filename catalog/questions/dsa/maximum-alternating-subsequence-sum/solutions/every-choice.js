/**
 * @param {number[]} nums
 * @return {number}
 */
function maxAlternatingSum(nums) {
    // The best score reachable from this choice, whose last pick was nums[last] (-1 for no picks).
    function choose(last, sign, score) {
        let best = score;  // stop here, with no more picks
        for (let i = last + 1; i < nums.length; i++) {
            const picked = sign * nums[i];  // added when sign is 1, taken away when it is -1
            best = Math.max(best, choose(i, -sign, score + picked));
        }
        return best;
    }
    return choose(-1, 1, 0);
}
