function maxAfterOr(a) {
    const orByParity = [0, 0];
    let best = 0;
    for (let i = 0; i < a.length; i++) {
        orByParity[i % 2] |= a[i];
        best = Math.max(best, orByParity[i % 2]);
    }
    return best;
}
