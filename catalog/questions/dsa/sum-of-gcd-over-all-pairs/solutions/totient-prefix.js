function sumGcd(n) {
    const phi = [];
    for (let i = 0; i <= n; i++) phi.push(i);
    for (let p = 2; p <= n; p++) {
        if (phi[p] === p) {
            for (let k = p; k <= n; k += p) phi[k] -= phi[k] / p;
        }
    }
    const prefix = new Array(n + 1).fill(0);
    for (let m = 2; m <= n; m++) prefix[m] = prefix[m - 1] + phi[m];
    let total = 0;
    for (let d = 1; d <= n; d++) {
        const size = Math.floor(n / d);
        const pairs = prefix[size];
        const adds = d * pairs;
        total += adds;
    }
    return total;
}
