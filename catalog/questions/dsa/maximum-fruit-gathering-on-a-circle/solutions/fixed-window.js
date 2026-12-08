function maxFruit(fruits, seconds) {
    const n = fruits.length;
    const k = Math.min(seconds, n);
    if (k === 0) return 0;
    let total = 0;
    for (let i = 0; i < k; i++) total += fruits[i];
    let best = total;
    for (let start = 1; start < n; start++) {
        total += fruits[(start + k - 1) % n] - fruits[start - 1];
        best = Math.max(best, total);
    }
    return best;
}
