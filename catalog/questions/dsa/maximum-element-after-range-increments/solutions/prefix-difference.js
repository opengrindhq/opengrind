function maxAfterRangeIncrements(n, operations) {
    const diff = new Array(n + 2).fill(0);
    for (const [l, r] of operations) {
        const past = r + 1;
        diff[l] += 1;
        diff[past] -= 1;
    }
    let best = 0, total = 0;
    for (let i = 1; i <= n; i++) {
        total += diff[i];
        best = Math.max(best, total);
    }
    return best;
}
