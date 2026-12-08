/**
 * @param {number[]} nums
 * @return {number}
 */
function minimumSum(nums) {
    const n = nums.length;
    const noValue = 1000000000;
    const before = new Array(n);
    const after = new Array(n);
    let smallest = noValue;
    for (let j = 0; j < n; j++) {
        before[j] = smallest;
        smallest = Math.min(smallest, nums[j]);
    }
    smallest = noValue;
    for (let j = n - 1; j >= 0; j--) {
        after[j] = smallest;
        smallest = Math.min(smallest, nums[j]);
    }
    let answer = -1;
    for (let j = 0; j < n; j++) {
        if (before[j] < nums[j] && after[j] < nums[j]) {
            const total = before[j] + nums[j] + after[j];
            if (answer === -1 || total < answer) answer = total;
        }
    }
    return answer;
}
