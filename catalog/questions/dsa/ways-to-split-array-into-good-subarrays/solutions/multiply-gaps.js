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
            if (lastOne === -1) {
                answer = 1;
            } else {
                // The piece holding this 1 can start at any place after the last 1.
                const places = i - lastOne;
                answer = (answer * places) % MOD;
            }
            lastOne = i;
        }
    }
    return answer;
}
