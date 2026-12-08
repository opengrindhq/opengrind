function countNiceSequences(arr) {
    const MOD = 1000000007;
    const n = arr.length;
    const composite = new Array(n + 1).fill(false);
    const primes = [];
    for (let i = 2; i <= n; i++) {
        if (composite[i]) continue;
        primes.push(i);
        for (let j = i * i; j <= n; j += i) composite[j] = true;
    }
    const required = new Map();
    for (let m = 1; m <= n; m++) {
        const x = arr[m - 1];
        if (x === -1) continue;
        if (x < 0 || x >= m) return 0;
        for (const p of primes) {
            if (p > m) break;
            let pj = p;
            for (let j = 1; m % pj === 0; j++) {
                const r = x % pj;
                const key = p * 100 + j;
                if (required.has(key) && required.get(key) !== r) return 0;
                required.set(key, r);
                pj *= p;
            }
        }
    }
    let result = 1;
    for (const p of primes) {
        let chain = [1];
        let prev = 1;
        let pj = p;
        for (let j = 1; pj <= n; j++) {
            const fixed = required.has(p * 100 + j) ? required.get(p * 100 + j) : null;
            const cur = new Array(pj).fill(0);
            for (let w = 0; w < pj; w++) {
                if (fixed === null || w === fixed) cur[w] = chain[w % prev];
            }
            chain = cur;
            prev = pj;
            pj *= p;
        }
        let total = 0;
        for (const v of chain) total += v;
        result = (result * (total % MOD)) % MOD;
    }
    return result;
}
