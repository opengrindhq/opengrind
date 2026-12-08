function coprimePrimeSums(n) {
    const phi = Array.from({length: n + 1}, (_, i) => i);
    const primes = [];
    for (let p = 2; p <= n; p++) {
        if (phi[p] === p) {
            primes.push(p);
            for (let m = p; m <= n; m += p) phi[m] -= phi[m] / p;
        }
    }
    const g = new Array(n + 1).fill(0);
    for (const p of primes) {
        for (let m = p; m <= n; m += p) g[m] += phi[m / p] + 1;
    }
    return g.slice(1);
}
