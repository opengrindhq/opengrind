function minOperations(a, b) {
    a = [...a].sort((x, y) => x - y);
    b = [...b].sort((x, y) => x - y);
    const n = a.length;
    // before[k]: gaps of the entries before a[k]. after[k]: gaps of those after it.
    const before = new Array(n + 1).fill(0);
    const after = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        const gap = Math.abs(a[i] - b[i]);
        before[i + 1] = before[i] + gap;
    }
    for (let j = n - 2; j >= 0; j--) {
        const right = j + 1;
        const gap = Math.abs(a[right] - b[right + 1]);
        after[j] = after[right] + gap;
    }
    let best = Infinity;
    for (let k = 0; k < n; k++) {
        const source = a[k], small = b[k], large = b[k + 1];
        const spread = Math.max(source, large) - Math.min(source, small);
        const total = before[k] + spread + after[k];
        best = Math.min(best, total);
    }
    return best + 1;
}
