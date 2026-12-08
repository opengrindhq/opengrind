/**
 * @param {number[]} nums
 * @param {number} k
 * @return {number[]}
 */
function mostCompetitive(nums, k) {
    const picks = [];
    const n = nums.length;
    for (let i = 0; i < n; i++) {
        while (picks.length > 0 && picks[picks.length - 1] > nums[i] && picks.length - 1 + (n - i) >= k) {
            picks.pop();
        }
        if (picks.length < k) {
            picks.push(nums[i]);
        }
    }
    return picks;
}
