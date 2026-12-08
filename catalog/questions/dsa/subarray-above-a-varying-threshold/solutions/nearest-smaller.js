/**
 * @param {number[]} nums
 * @param {number} threshold
 * @return {number}
 */
function validSubarraySize(nums, threshold) {
    const n = nums.length;
    // left[i]: nearest position to the left holding a smaller value, or -1.
    // right[i]: nearest position to the right holding a value no larger than nums[i], or n.
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(n);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length > 0 && nums[stack[stack.length - 1]] >= nums[i]) {
            right[stack.pop()] = i;
        }
        left[i] = stack.length > 0 ? stack[stack.length - 1] : -1;
        stack.push(i);
    }
    for (let i = 0; i < n; i++) {
        const size = right[i] - left[i] - 1;
        if (nums[i] * size > threshold) return size;
    }
    return -1;
}
