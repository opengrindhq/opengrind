function numberOfSequence(n, sick) {
    // BigInt keeps products of two residues exact.
    const MOD = 1000000007n;
    const total = n - sick.length;
    const fact = new Array(total + 1);
    fact[0] = 1n;
    for (let i = 1; i <= total; i++) fact[i] = (fact[i - 1] * BigInt(i)) % MOD;
    const pow2 = new Array(n + 1);
    pow2[0] = 1n;
    for (let i = 1; i <= n; i++) pow2[i] = (pow2[i - 1] * 2n) % MOD;
    // Modular inverse of fact[total] by repeated squaring; the others follow from it.
    let inv = 1n, base = fact[total], e = MOD - 2n;
    while (e > 0n) {
        if (e & 1n) inv = (inv * base) % MOD;
        base = (base * base) % MOD;
        e >>= 1n;
    }
    const invFact = new Array(total + 1);
    invFact[total] = inv;
    for (let i = total; i >= 1; i--) invFact[i - 1] = (invFact[i] * BigInt(i)) % MOD;
    // Groups: before the first sick person, after the last, and between each neighbouring pair.
    const groups = [sick[0], n - 1 - sick[sick.length - 1]];
    for (let i = 0; i + 1 < sick.length; i++) groups.push(sick[i + 1] - sick[i] - 1);
    let ans = fact[total];
    for (const g of groups) ans = (ans * invFact[g]) % MOD;
    // A group with sick people on both sides: two choices per member after the first.
    for (let i = 0; i + 1 < sick.length; i++) {
        const gap = sick[i + 1] - sick[i] - 1;
        if (gap > 0) ans = (ans * pow2[gap - 1]) % MOD;
    }
    return Number(ans);
}
