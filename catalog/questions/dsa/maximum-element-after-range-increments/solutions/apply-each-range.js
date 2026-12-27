function maxAfterRangeIncrements(n, operations) {
    const arr = new Array(n + 1).fill(0);
    for (const [l, r] of operations) {
        for (let i = l; i <= r; i++) {
            arr[i] += 1;
        }
    }
    let best = 0;
    for (let i = 1; i <= n; i++) {
        best = Math.max(best, arr[i]);
    }
    return best;
}
