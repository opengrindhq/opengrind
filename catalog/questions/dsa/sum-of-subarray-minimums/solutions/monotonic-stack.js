/**
 * @param {number[]} arr
 * @return {number}
 */
function sumSubarrayMins(arr) {
    const MOD = 1000000007;
    const n = arr.length;
    // left[i]: how many starts arr[i] can pair with, back to the nearest strictly smaller value.
    // right[i]: how many ends it can pair with, on to the nearest smaller-or-equal value.
    // The tie rule gives each piece exactly one owner: its rightmost smallest value.
    const left = new Array(n).fill(0);
    const right = new Array(n).fill(0);
    let stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length && arr[stack[stack.length - 1]] >= arr[i]) stack.pop();
        const before = stack.length ? stack[stack.length - 1] : -1;
        stack.push(i);
        const starts = i - before;
        left[i] = starts;
    }
    stack = [];
    for (let i = n - 1; i >= 0; i--) {
        while (stack.length && arr[stack[stack.length - 1]] > arr[i]) stack.pop();
        const after = stack.length ? stack[stack.length - 1] : n;
        stack.push(i);
        const ends = after - i;
        right[i] = ends;
    }
    let total = 0;
    for (let k = 0; k < n; k++) {
        const pieces = left[k] * right[k]; // any of its starts with any of its ends
        const added = arr[k] * pieces; // under 10^13, so a number holds it exactly
        total = (total + added) % MOD;
    }
    return total;
}
