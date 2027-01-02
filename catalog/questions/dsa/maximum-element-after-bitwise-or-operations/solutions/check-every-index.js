function maxAfterOr(a) {
    let best = 0;
    for (let i = 0; i < a.length; i++) {
        let reach = 0;
        for (let j = i % 2; j <= i; j += 2) {
            reach |= a[j];
        }
        best = Math.max(best, reach);
    }
    return best;
}
