function primeNeighbors(queries) {
    const limit = Math.max(...queries) + 2;
    const isPrime = new Array(limit).fill(true);
    isPrime[0] = isPrime[1] = false;
    for (let i = 2; i * i < limit; i++) {
        if (isPrime[i]) {
            // A multiple between i and i * i has a smaller prime factor, so it is already struck out.
            const square = i * i;
            for (let j = square; j < limit; j += i) isPrime[j] = false;
        }
    }
    const out = [];
    for (const n of queries) {
        const below = n - 1, above = n + 1;
        out.push(isPrime[below] && isPrime[above]);
    }
    return out;
}
