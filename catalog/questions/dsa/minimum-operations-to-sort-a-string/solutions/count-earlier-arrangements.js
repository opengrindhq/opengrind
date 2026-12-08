/**
 * @param {string} s
 * @return {number}
 */
function minOperationsToSort(s) {
    const MOD = 1000000007n;
    const n = s.length;
    const fact = [1n];
    for (let i = 1; i <= n; i++) fact.push((fact[i - 1] * BigInt(i)) % MOD);
    let inv = 1n, base = fact[n];
    for (let e = MOD - 2n; e > 0n; e >>= 1n) {
        if (e & 1n) inv = (inv * base) % MOD;
        base = (base * base) % MOD;
    }
    const invFact = new Array(n + 1);
    invFact[n] = inv;
    for (let i = n; i > 0; i--) invFact[i - 1] = (invFact[i] * BigInt(i)) % MOD;

    const count = new Array(26).fill(0);
    for (let i = 0; i < n; i++) count[s.charCodeAt(i) - 97]++;
    let answer = 0n;
    for (let i = 0; i < n; i++) {
        const letter = s.charCodeAt(i) - 97;
        let smaller = 0;
        for (let c = 0; c < letter; c++) smaller += count[c];
        if (smaller > 0) {
            let weight = 1n;
            for (let c = 0; c < 26; c++) weight = (weight * invFact[count[c]]) % MOD;
            answer = (answer + ((fact[n - i - 1] * weight) % MOD) * BigInt(smaller)) % MOD;
        }
        count[letter]--;
    }
    return Number(answer);
}
