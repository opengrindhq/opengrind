/**
 * @param {number[]} nums
 * @return {number}
 */
function subArrayRanges(nums) {
    // The total is the sum of every piece's largest value minus the sum of every piece's smallest.
    // The smallest values are the largest values of the negated list, with the sign flipped.
    const largest = sumOfLargest(nums);
    const negated = nums.map((x) => -x);
    return largest + sumOfLargest(negated);
}

function sumOfLargest(values) {
    const n = values.length;
    const left = new Array(n).fill(0);
    const right = new Array(n).fill(0);
    let stack = [];
    for (let i = 0; i < n; i++) {
        const value = values[i];
        while (stack.length && values[stack[stack.length - 1]] < value) stack.pop();
        const before = stack.length ? stack[stack.length - 1] : -1;
        const starts = i - before;
        left[i] = starts;
        stack.push(i);
    }
    stack = [];
    for (let i = n - 1; i >= 0; i--) {
        const value = values[i];
        // Ties go to the leftmost copy, so each piece is counted once.
        while (stack.length && values[stack[stack.length - 1]] <= value) stack.pop();
        const after = stack.length ? stack[stack.length - 1] : n;
        const ends = after - i;
        right[i] = ends;
        stack.push(i);
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        const value = values[i];
        const pieces = left[i] * right[i];
        const added = value * pieces;
        total += added;
    }
    return total;
}
