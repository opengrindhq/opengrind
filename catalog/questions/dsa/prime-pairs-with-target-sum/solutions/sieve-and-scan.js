function findPrimePairs(n) {
    const isPrime = new Array(n + 1).fill(true);
    for (let p = 2; p * p <= n; p++) {
        if (isPrime[p]) {
            for (let m = p * p; m <= n; m += p) isPrime[m] = false;
        }
    }
    const pairs = [];
    for (let x = 2; x <= Math.floor(n / 2); x++) {
        if (isPrime[x] && isPrime[n - x]) pairs.push([x, n - x]);
    }
    return pairs;
}
