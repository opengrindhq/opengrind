function maxOfMins(arr) {
    const n = arr.length;
    const none = -1e18;
    const left = new Array(n).fill(-1);
    const right = new Array(n).fill(n);
    const open = [];
    for (let i = 0; i < n; i++) {
        while (open.length > 0 && arr[open[open.length - 1]] >= arr[i]) {
            right[open.pop()] = i;
        }
        left[i] = open.length > 0 ? open[open.length - 1] : -1;
        open.push(i);
    }
    const best = new Array(n + 2).fill(none);
    for (let i = 0; i < n; i++) {
        const span = right[i] - left[i] - 1;
        best[span] = Math.max(best[span], arr[i]);
    }
    for (let k = n - 1; k >= 1; k--) best[k] = Math.max(best[k], best[k + 1]);
    return best.slice(1, n + 1);
}
