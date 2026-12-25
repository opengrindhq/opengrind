function minPartitions(n) {
    let best = 0;
    for (const c of n) {
        const digit = Number(c);
        best = Math.max(best, digit);
    }
    return best;
}
