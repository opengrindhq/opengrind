function countTilings(n) {
    const MOD = 1000000007;
    // f[w] is how many tilings a strip w columns wide has. An empty strip has one: no pieces.
    const f = [1];
    for (let width = 1; width <= n; width++) {
        // Sort the tilings by how they start. A start wider than the strip adds none.
        const domino = f[width - 1];
        const square = width >= 2 ? f[width - 2] : 0;
        const lPair = width >= 3 ? 2 * f[width - 3] : 0; // two locked L-trominoes, either way up
        const total = (domino + square + lPair) % MOD;
        f.push(total);
    }
    return f[n];
}
