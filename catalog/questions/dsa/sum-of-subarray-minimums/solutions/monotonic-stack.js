/**
 * @param {number[]} arr
 * @return {number}
 */
function sumSubarrayMins(arr) {
    const MOD = 1000000007;
    const n = arr.length;
    // left[i]: starts that can pair with i, up to the nearest strictly smaller value on the left.
    // right[i]: ends that can pair with i, up to the nearest smaller-or-equal value on the right.
    const left = new Array(n);
    const right = new Array(n);
    let stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length && arr[stack[stack.length - 1]] >= arr[i]) stack.pop();
        left[i] = i - (stack.length ? stack[stack.length - 1] : -1);
        stack.push(i);
    }
    stack = [];
    for (let i = n - 1; i >= 0; i--) {
        while (stack.length && arr[stack[stack.length - 1]] > arr[i]) stack.pop();
        right[i] = (stack.length ? stack[stack.length - 1] : n) - i;
        stack.push(i);
    }
    let total = 0;
    for (let i = 0; i < n; i++) {
        total = (total + ((arr[i] * left[i]) % MOD) * right[i]) % MOD;
    }
    return total;
}
