function squareFreeSubsets(nums) {
    const MOD = 1000000007;
    const PRIMES = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];
    const counts = new Array(31).fill(0);
    for (const v of nums) {
        counts[v]++;
    }
    const values = [];
    for (let v = 2; v <= 30; v++) {
        if (counts[v] > 0) {
            values.push(v);
        }
    }
    // A prime that divides no value never needs a bit.
    const primes = PRIMES.filter((p) => values.some((v) => v % p === 0));
    const ways = new Array(1 << primes.length).fill(0);
    ways[0] = 1;
    for (const v of values) {
        let mask = 0;
        let squareFree = true;
        for (let i = 0; i < primes.length; i++) {
            const p = primes[i];
            if (v % (p * p) === 0) {
                squareFree = false;
                break;
            }
            if (v % p === 0) {
                mask |= 1 << i;
            }
        }
        if (!squareFree) {
            continue;
        }
        // Only one copy of v can be picked, since copies share every prime; each copy is a separate choice.
        for (let used = 0; used < ways.length; used++) {
            if ((used & mask) === 0) {
                // Below 10^9 * 1000, so this stays an exact number.
                ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD;
            }
        }
    }
    let total = 0;
    for (const w of ways) {
        total = (total + w) % MOD;
    }
    let withOnes = total;
    for (let i = 0; i < counts[1]; i++) {
        withOnes = (withOnes * 2) % MOD;
    }
    const answer = (withOnes - 1 + MOD) % MOD;
    return answer;
}
