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
    const stack = [];  // positions still waiting for their right stop
    for (let i = 0; i < n; i++) {
        while (stack.length > 0 && nums[stack[stack.length - 1]] >= nums[i]) {
            const done = stack.pop();
            right[done] = i;
        }
        const below = stack.length > 0 ? stack[stack.length - 1] : -1;
        stack.push(i);
        left[i] = below;
    }
    // Between its two stops every value is at least nums[low], so nums[low] is the smallest value there.
    for (let low = 0; low < n; low++) {
        const start = left[low] + 1;
        const end = right[low] - 1;
        const size = end - start + 1;
        const product = nums[low] * size;
        if (product > threshold) return size;
    }
    return -1;
}
