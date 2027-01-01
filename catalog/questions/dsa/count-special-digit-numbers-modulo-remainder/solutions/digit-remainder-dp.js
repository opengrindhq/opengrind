function countSpecialDigitNumbers(d, e, f) {
    const MOD = 1000000007;
    // Sieve the primes up to position d.
    const isPrime = new Array(d + 2).fill(true);
    isPrime[0] = false;
    isPrime[1] = false;
    for (let i = 2; i * i <= d + 1; i++)
        if (isPrime[i])
            for (let j = i * i; j <= d + 1; j += i) isPrime[j] = false;
    // ways[r] counts the prefixes so far whose value leaves remainder r mod e.
    let ways = new Array(e).fill(0);
    ways[0] = 1;
    for (let k = 1; k <= d; k++) {
        let allowed;
        if (isPrime[k]) allowed = [2, 3, 5, 7];
        else if (k === 1) allowed = [1, 4, 6, 8, 9];
        else allowed = [0, 1, 4, 6, 8, 9];
        const before = ways;
        ways = new Array(e).fill(0);
        // Only a remainder some prefix leaves has anything to extend.
        const reached = [];
        for (let r = 0; r < e; r++) if (before[r] > 0) reached.push(r);
        for (const r of reached) {
            // The new remainder each digit leads to.
            const landed = allowed.map((c) => (r * 10 + c) % e);
            for (const nr of landed) ways[nr] = (ways[nr] + before[r]) % MOD;
        }
    }
    return ways[f] % MOD;
}
