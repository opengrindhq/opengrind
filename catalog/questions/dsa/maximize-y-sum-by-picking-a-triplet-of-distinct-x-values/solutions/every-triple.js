function maxYSum(x, y) {
    const n = x.length;
    let best = null; // no allowed triple seen yet
    for (let i = 0; i < n - 2; i++) {
        for (let j = i + 1; j < n - 1; j++) {
            for (let k = j + 1; k < n; k++) {
                const total = y[i] + y[j] + y[k];
                const distinct = x[i] !== x[j] && x[i] !== x[k] && x[j] !== x[k];
                if (distinct && (best === null || total > best)) best = total;
            }
        }
    }
    return best === null ? -1 : best;
}
