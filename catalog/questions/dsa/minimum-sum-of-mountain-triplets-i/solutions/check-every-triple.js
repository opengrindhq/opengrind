/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumSum(nums) {
    const n = nums.length;
    let answer = -1;
    for (let a = 0; a < n; a++) {
        for (let b = a + 1; b < n; b++) {
            for (let c = b + 1; c < n; c++) {
                if (nums[a] < nums[b] && nums[c] < nums[b]) {
                    const total = nums[a] + nums[b] + nums[c];
                    if (answer === -1 || total < answer) answer = total;
                }
            }
        }
    }
    return answer;
}
