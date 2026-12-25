function maxOfMins(arr) {
    const n = arr.length;
    const NONE = -Infinity;
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(n);
    const stack = [];
    for (let i = 0; i < n; i++) {
        while (stack.length > 0 && arr[stack[stack.length - 1]] >= arr[i]) {
            right[stack.pop()] = i;
        }
        left[i] = stack.length > 0 ? stack[stack.length - 1] : -1;
        stack.push(i);
    }
    const best = new Array(n + 2).fill(NONE);
    for (let i = 0; i < n; i++) {
        const first = left[i] + 1;
        const last = right[i] - 1;
        const span = last - first + 1;
        best[span] = Math.max(best[span], arr[i]);
    }
    for (let k = n - 1; k >= 1; k--) {
        const longer = best[k + 1];
        best[k] = Math.max(best[k], longer);
    }
    return best.slice(1, n + 1);
}
