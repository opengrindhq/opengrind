/**
 * @param {number[]} nums
 * @return {number}
 */
function subArrayRanges(nums) {
    // The total is the sum of every piece's largest value minus the sum of every piece's smallest.
    return sumOfLargest(nums) + sumOfLargest(nums.map((x) => -x));
}

function sumOfLargest(values) {
    const n = values.length;
    const left = new Array(n), right = new Array(n);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length && values[stack[stack.length - 1]] < values[i]) stack.pop();
        left[i] = i - (stack.length ? stack[stack.length - 1] : -1);
        stack.push(i);
    }
    stack.length = 0;
    for (let i = n - 1; i >= 0; i--) {
        // Ties go to the leftmost copy, so each piece is counted once.
        while (stack.length && values[stack[stack.length - 1]] <= values[i]) stack.pop();
        right[i] = (stack.length ? stack[stack.length - 1] : n) - i;
        stack.push(i);
    }
    let total = 0;
    for (let i = 0; i < n; i++) total += values[i] * left[i] * right[i];
    return total;
}
