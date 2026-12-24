function largestComponentSize(nums) {
    const limit = Math.max(...nums) + 1;
    // smallest prime factor of every value up to the limit
    const smallest = Array.from({ length: limit }, (_, i) => i);
    for (let d = 2; d * d < limit; d++) {
        if (smallest[d] === d) {
            for (let m = d * d; m < limit; m += d) {
                if (smallest[m] === m) smallest[m] = d;
            }
        }
    }

    const parent = Array.from({ length: limit }, (_, i) => i);
    const find = (x) => {
        while (parent[x] !== x) {
            parent[x] = parent[parent[x]];
            x = parent[x];
        }
        return x;
    };

    // Join each number to each of its primes; numbers sharing a prime meet at that prime.
    for (const num of nums) {
        let x = num;
        while (x > 1) {
            const p = smallest[x];
            const rootNum = find(num), rootP = find(p);
            parent[rootNum] = rootP;
            while (x % p === 0) x /= p;
        }
    }

    const counts = new Array(limit).fill(0);
    let best = 1;
    for (const num of nums) {
        const root = find(num);
        counts[root]++;
        best = Math.max(best, counts[root]);
    }
    return best;
}
