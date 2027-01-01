function countGoodSubsets(nums) {
    const MOD = 1000000007;
    const primes = [2, 3, 5, 7, 11, 13, 17, 19, 23, 29];

    // The primes of v, one bit for each. 0 when a prime divides v twice.
    function primeMask(v) {
        let mask = 0;
        for (let i = 0; i < primes.length; i++) {
            if (v % primes[i] === 0) {
                v /= primes[i];
                if (v % primes[i] === 0) return 0;
                mask |= 1 << i;
            }
        }
        return mask;
    }

    const counts = new Array(31).fill(0);
    for (const v of nums) counts[v]++;
    const ones = counts[1];

    // ways[used]: how many subsets so far use exactly the primes in used.
    const ways = new Array(1 << primes.length).fill(0);
    ways[0] = 1;
    for (let v = 2; v <= 30; v++) {
        const copies = counts[v];
        if (copies === 0) continue;
        const m = primeMask(v);
        const squareFree = m > 0;
        if (!squareFree) continue;
        for (let used = 0; used < ways.length; used++) {
            const count = ways[used];
            if ((used & m) !== 0 || count === 0) continue;
            const joined = used | m;
            const added = count * copies;
            ways[joined] = (ways[joined] + added) % MOD;
        }
    }

    let total = 0;
    for (let used = 1; used < ways.length; used++) total = (total + ways[used]) % MOD;
    let answer = total;
    for (let i = 0; i < ones; i++) answer = (answer * 2) % MOD;
    return answer;
}
