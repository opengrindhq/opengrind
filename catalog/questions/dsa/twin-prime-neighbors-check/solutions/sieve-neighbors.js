function primeNeighbors(queries) {
    const limit = Math.max(...queries) + 2;
    const isPrime = new Array(limit).fill(true);
    isPrime[0] = isPrime[1] = false;
    for (let i = 2; i * i < limit; i++) {
        if (isPrime[i]) {
            for (let j = i * i; j < limit; j += i) isPrime[j] = false;
        }
    }
    return queries.map(n => isPrime[n - 1] && isPrime[n + 1]);
}
