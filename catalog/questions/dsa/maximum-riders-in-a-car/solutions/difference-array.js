function maxRiders(low, high) {
    const n = low.length;
    const diff = new Array(n + 1).fill(0);
    for (let i = 0; i < n; i++) {
        if (low[i] > n - 1) continue;
        diff[low[i]]++;
        diff[Math.min(high[i], n - 1) + 1]--;
    }
    let cover = 0, best = 0;
    for (let v = 0; v < n; v++) {
        cover += diff[v];
        if (cover >= v + 1) best = v + 1;
    }
    return best;
}
