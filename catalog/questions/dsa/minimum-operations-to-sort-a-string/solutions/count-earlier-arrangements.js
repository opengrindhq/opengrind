/**
 * @param {string} s
 * @return {number}
 */
function minOperationsToSort(s) {
    const MOD = 1000000007n;
    const n = s.length;
    const fact = [1n];
    for (let k = 1; k <= n; k++) fact.push((fact[k - 1] * BigInt(k)) % MOD);
    // invFact[k] divides by fact[k] under the modulus.
    let inv = 1n, base = fact[n];
    for (let e = MOD - 2n; e > 0n; e >>= 1n) {
        if (e & 1n) inv = (inv * base) % MOD;
        base = (base * base) % MOD;
    }
    const invFact = new Array(n + 1);
    invFact[n] = inv;
    for (let k = n; k > 0; k--) invFact[k - 1] = (invFact[k] * BigInt(k)) % MOD;

    const count = new Array(26).fill(0);
    for (let i = 0; i < n; i++) count[s.charCodeAt(i) - 97]++;
    let answer = 0n;
    for (let i = 0; i < n; i++) {
        const letter = s.charCodeAt(i) - 97;
        let smaller = 0;
        for (let c = 0; c < letter; c++) smaller += count[c];
        const orders = fact[n - i - 1]; // orders of the letters behind this place
        const toldApart = (BigInt(smaller) * orders) % MOD; // as if equal letters were different
        let added = toldApart;
        if (smaller > 0) {
            for (const c of count) added = (added * invFact[c]) % MOD; // c equal letters in any order are one string
        }
        answer = (answer + added) % MOD;
        count[letter]--;
    }
    return Number(answer);
}
