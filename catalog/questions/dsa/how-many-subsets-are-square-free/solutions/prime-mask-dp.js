function squareFreeSubsets(nums) {
    const MOD = 1000000007;
    const primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];
    const counts = new Array(31).fill(0);
    for (const v of nums) {
        counts[v]++;
    }
    const full = 1 << primes.length;
    const ways = new Array(full).fill(0);
    ways[0] = 1;
    for (let v = 2; v <= 30; v++) {
        if (counts[v] === 0) {
            continue;
        }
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
        for (let used = full - 1; used >= 0; used--) {
            if ((used & mask) === 0) {
                ways[used | mask] = (ways[used | mask] + ways[used] * counts[v]) % MOD;
            }
        }
    }
    let total = 0;
    for (const w of ways) {
        total = (total + w) % MOD;
    }
    let power = 1n;
    for (let i = 0; i < counts[1]; i++) {
        power = (power * 2n) % 1000000007n;
    }
    const product = (BigInt(total) * power) % 1000000007n;
    return Number((product - 1n + 1000000007n) % 1000000007n);
}
