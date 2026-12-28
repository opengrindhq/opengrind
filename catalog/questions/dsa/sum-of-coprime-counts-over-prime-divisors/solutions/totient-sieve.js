function coprimePrimeSums(n) {
    const phi = Array.from({length: n + 1}, (_, i) => i);
    const primes = [];
    for (let p = 2; p <= n; p++) {
        if (phi[p] === p) {
            primes.push(p);
            for (let m = p; m <= n; m += p) {
                const share = phi[m] / p;
                phi[m] -= share;
            }
        }
    }
    const s = new Array(n + 1).fill(0);
    for (const q of primes) {
        for (let m = q; m <= n; m += q) {
            const x = m / q;
            const c = phi[x] + 1;
            s[m] += c;
        }
    }
    return s.slice(1);
}
