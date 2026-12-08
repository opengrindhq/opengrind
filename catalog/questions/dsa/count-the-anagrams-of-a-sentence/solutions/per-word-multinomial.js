// Counts use BigInt because products of two residues can pass 2^53.
const MOD = 1000000007n;

function powMod(base, exp) {
    let result = 1n;
    base %= MOD;
    while (exp > 0n) {
        if (exp & 1n) result = result * base % MOD;
        base = base * base % MOD;
        exp >>= 1n;
    }
    return result;
}

function countSentenceAnagrams(s) {
    const n = s.length;
    const fact = new Array(n + 1);
    const invFact = new Array(n + 1);
    fact[0] = 1n;
    for (let i = 1; i <= n; i++) fact[i] = fact[i - 1] * BigInt(i) % MOD;
    invFact[n] = powMod(fact[n], MOD - 2n);
    for (let i = n; i > 0; i--) invFact[i - 1] = invFact[i] * BigInt(i) % MOD;

    let total = 1n;
    let i = 0;
    while (i < n) {
        let j = i;
        const letters = new Array(26).fill(0);
        while (j < n && s[j] !== ' ') {
            letters[s.charCodeAt(j) - 97]++;
            j++;
        }
        let ways = fact[j - i];
        for (const c of letters) ways = ways * invFact[c] % MOD;
        total = total * ways % MOD;
        i = j + 1;
    }
    return Number(total);
}
