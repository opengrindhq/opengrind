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
    for (let i = 0; i < n; i++) {
        before[i] = smallest;
        smallest = Math.min(smallest, nums[i]);
    }
    smallest = noValue;
    for (let j = n - 1; j >= 0; j--) {
        after[j] = smallest;
        smallest = Math.min(smallest, nums[j]);
    }
    let answer = -1;
    for (let middle = 0; middle < n; middle++) {
        if (before[middle] < nums[middle] && after[middle] < nums[middle]) {
            const total = before[middle] + nums[middle] + after[middle];
            if (answer === -1 || total < answer) answer = total;
        }
    }
    return answer;
}
