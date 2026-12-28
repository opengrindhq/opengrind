/**
 * @param {number[]} nums
 * @return {number}
 */
function sumOfMaximums(nums) {
    const n = nums.length;
    // left[i]: how many starts nums[i] can use, back to the nearest value at least as large.
    // right[i]: how many ends it can use, on to the nearest strictly larger value.
    // The tie rule gives each piece exactly one owner: its leftmost largest value.
    const left = new Array(n).fill(0);
    const right = new Array(n).fill(0);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length && nums[stack[stack.length - 1]] < nums[i]) stack.pop();
        const before = stack.length ? stack[stack.length - 1] : -1;
        stack.push(i);
        const starts = i - before;
        left[i] = starts;
    }
    stack.length = 0;
    for (let i = n - 1; i >= 0; i--) {
        while (stack.length && nums[stack[stack.length - 1]] <= nums[i]) stack.pop();
        const after = stack.length ? stack[stack.length - 1] : n;
        stack.push(i);
        const ends = after - i;
        right[i] = ends;
    }
    let total = 0;
    for (let k = 0; k < n; k++) {
        const pieces = left[k] * right[k];  // any of its starts with any of its ends
        const added = nums[k] * pieces;
        total += added;
    }
    return total;
}
