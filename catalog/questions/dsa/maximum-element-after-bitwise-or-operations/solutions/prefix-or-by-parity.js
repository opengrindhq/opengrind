function maxAfterOr(a) {
    const orByParity = [0, 0];
    let best = 0;
    for (let i = 0; i < a.length; i++) {
        const carried = orByParity[i % 2];
        const reach = carried | a[i];
        orByParity[i % 2] = reach;
        best = Math.max(best, reach);
    }
    return best;
}
