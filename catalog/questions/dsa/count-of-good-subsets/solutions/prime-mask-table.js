function countGoodSubsets(nums) {
    const MOD = 1000000007;
    const primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];
    const counts = new Array(31).fill(0);
    let ones = 0;
    for (const v of nums) {
        if (v === 1) ones++;
        else counts[v]++;
    }
    const ways = new Array(1 << primes.length).fill(0);
    ways[0] = 1;
    for (let v = 2; v <= 30; v++) {
        if (counts[v] === 0) continue;
        let m = 0, rest = v, squareFree = true;
        for (let i = 0; i < primes.length; i++) {
            if (rest % primes[i] === 0) {
                rest /= primes[i];
                if (rest % primes[i] === 0) squareFree = false;
                m |= 1 << i;
            }
        }
        if (!squareFree) continue;
        for (let mask = ways.length - 1; mask >= 0; mask--) {
            if ((mask & m) === 0 && ways[mask] !== 0) {
                ways[mask | m] = (ways[mask | m] + ways[mask] * counts[v]) % MOD;
            }
        }
    }
    let total = 0;
    for (let mask = 1; mask < ways.length; mask++) total = (total + ways[mask]) % MOD;
    let power = 1;
    for (let i = 0; i < ones; i++) power = (power * 2) % MOD;
    return Number((BigInt(total) * BigInt(power)) % 1000000007n);
}
