function countGoodArrays(n, m, k) {
    const MOD = 1000000007;
    let fills = m;
    for (let i = 0; i < n - 1 - k; i++) fills = fills * (m - 1) % MOD;
    // row[copies]: the ways to choose that many copying positions out of the spots so far.
    let row = [1];
    for (let spots = 1; spots < n; spots++) {
        const grown = [];
        for (let copies = 0; copies <= Math.min(spots, k); copies++) {
            const ifChanges = copies < spots ? row[copies] : 0;
            const ifCopies = copies > 0 ? row[copies - 1] : 0;
            const shapes = (ifChanges + ifCopies) % MOD;
            grown.push(shapes);
        }
        row = grown;
    }
    // Two numbers near a billion multiply past what a plain number holds exactly.
    return Number(BigInt(row[k]) * BigInt(fills) % BigInt(MOD));
}
