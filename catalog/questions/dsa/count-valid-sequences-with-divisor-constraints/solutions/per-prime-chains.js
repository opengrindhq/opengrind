function countNiceSequences(arr) {
    const MOD = 1000000007;
    const n = arr.length;
    const isPrime = new Array(n + 1).fill(true);
    const primes = [];
    for (let i = 2; i <= n; i++) {
        if (!isPrime[i]) continue;
        primes.push(i);
        for (let j = i * i; j <= n; j += i) isPrime[j] = false;
    }

    // known[position] is the value a power of a prime must hold, or -1 while it is free.
    const known = new Array(n + 1).fill(-1);
    for (let m = 1; m <= n; m++) {
        const entry = arr[m - 1];
        if (entry === -1) continue;
        if (entry < 0 || entry >= m) return 0;
        for (const factor of primes) {
            if (factor > m) break;
            let power = factor;
            while (m % power === 0) {
                const position = power;
                const before = known[position];
                const needed = entry % position;
                if (before !== -1 && before !== needed) return 0;
                known[position] = needed;
                power *= factor;
            }
        }
    }

    let result = 1;
    for (const p of primes) {
        let ways = [1];
        let previous = 1;
        let power = p;
        while (power <= n) {
            const position = power;
            const row = new Array(position).fill(0);
            for (let value = 0; value < position; value++) {
                if (known[position] === -1 || known[position] === value) row[value] = ways[value % previous];
            }
            ways = row;
            previous = position;
            power *= p;
        }
        let choices = 0;
        for (const way of ways) choices += way;
        result = (result * choices) % MOD;
    }
    return result;
}
