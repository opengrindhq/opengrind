/**
 * @param {number[]} nums
 * @return {number}
 */
function firstMissingPositive(nums) {
    const n = nums.length;
    // One of 1 to n + 1 is always missing, so this loop always returns.
    for (let answer = 1; ; answer++) {
        let at = 0;
        while (at < n && nums[at] !== answer) {
            at++;
        }
        if (at === n) {
            return answer;
        }
    }
}
