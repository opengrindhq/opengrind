function maxAfterRangeIncrements(n, operations) {
    const diff = new Array(n + 2).fill(0);
    for (const [l, r] of operations) {
        diff[l] += 1;
        diff[r + 1] -= 1;
    }
    let best = 0, cur = 0;
    for (let i = 1; i <= n; i++) {
        cur += diff[i];
        best = Math.max(best, cur);
    }
    return best;
}
