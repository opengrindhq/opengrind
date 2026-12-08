function maxSum(arr1, arr2) {
    const n = arr1.length;
    const top = (i, s) => (s === 0 ? arr1[i] : arr2[i]);
    const bottom = (i, s) => (s === 0 ? arr2[i] : arr1[i]);
    let best = [Math.abs(arr1[0] - arr2[0]), Math.abs(arr1[0] - arr2[0])];
    for (let i = 1; i < n; i++) {
        const next = [0, 0];
        for (let t = 0; t < 2; t++) {
            const fromKeep = best[0] + Math.abs(top(i, t) - bottom(i - 1, 0));
            const fromSwap = best[1] + Math.abs(top(i, t) - bottom(i - 1, 1));
            next[t] = Math.max(fromKeep, fromSwap) + Math.abs(top(i, t) - bottom(i, t));
        }
        best = next;
    }
    return Math.max(best[0], best[1]);
}
