/**
 * @param {number[]} nums
 * @return {number}
 */
function numberOfGoodSubarraySplits(nums) {
    const MOD = 1000000007;
    const pieces = [];
    let ways = 0;

    function cutFrom(start) {
        if (start === nums.length) {
            ways++;
            return;
        }
        let ones = 0;
        for (let end = start; end < nums.length; end++) {
            ones += nums[end];
            if (ones === 2) break;
            if (ones === 1) {
                // This piece holds one 1, so it may end here. Then cut the rest in every way.
                pieces.push(nums.slice(start, end + 1));
                cutFrom(end + 1);
                pieces.pop();
            }
        }
    }

    cutFrom(0);
    return ways % MOD;
}
