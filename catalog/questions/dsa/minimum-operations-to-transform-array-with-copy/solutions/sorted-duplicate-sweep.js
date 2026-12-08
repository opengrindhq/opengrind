function minOperations(a, b) {
    a = [...a].sort((x, y) => x - y);
    b = [...b].sort((x, y) => x - y);
    const n = a.length;
    const pre = new Array(n + 1).fill(0);
    const suf = new Array(n + 1).fill(0);
    for (let t = 0; t < n; t++) pre[t + 1] = pre[t] + Math.abs(a[t] - b[t]);
    for (let t = n - 2; t >= 0; t--) suf[t] = suf[t + 1] + Math.abs(a[t + 1] - b[t + 2]);
    let best = Infinity;
    for (let k = 0; k < n; k++)
        best = Math.min(best, pre[k] + suf[k] + Math.max(a[k], b[k + 1]) - Math.min(a[k], b[k]));
    return best + 1;
}
