/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfMaximums(nums) {
    const n = nums.length;
    const left = new Array(n);
    const right = new Array(n);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length && nums[stack[stack.length - 1]] < nums[i]) stack.pop();
        left[i] = i - (stack.length ? stack[stack.length - 1] : -1);
        stack.push(i);
    }
    stack.length = 0;
    for (let i = n - 1; i >= 0; i--) {
        while (stack.length && nums[stack[stack.length - 1]] <= nums[i]) stack.pop();
        right[i] = (stack.length ? stack[stack.length - 1] : n) - i;
        stack.push(i);
    }
    let total = 0;
    for (let i = 0; i < n; i++) total += nums[i] * left[i] * right[i];
    return total;
}
