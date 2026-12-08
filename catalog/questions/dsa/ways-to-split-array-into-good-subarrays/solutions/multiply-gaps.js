/**
 * @param {number[]} nums
 * @return {number}
 */
function numberOfGoodSubarraySplits(nums) {
    const MOD = 1000000007;
    let answer = 0;
    let lastOne = -1;
    for (let i = 0; i < nums.length; i++) {
        if (nums[i] === 1) {
            answer = lastOne === -1 ? 1 : (answer * (i - lastOne)) % MOD;
            lastOne = i;
        }
    }
    return answer;
}
