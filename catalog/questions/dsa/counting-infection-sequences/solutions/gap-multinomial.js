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
    // Every way to line up the healthy people, allowed or not.
    let ans = fact[total];
    let start = 0;
    // Each sick person closes the group of healthy people before them; n closes the last group.
    for (let i = 0; i <= sick.length; i++) {
        const end = i < sick.length ? sick[i] : n;
        const size = end - start;
        let allowed = 1n;
        // Sick on both sides: two choices for everyone but the last one left.
        if (start > 0 && end < n && size > 0) allowed = pow2[size - 1];
        // Of this group's line-ups, keep only the allowed ones.
        ans = (((ans * invFact[size]) % MOD) * allowed) % MOD;
        start = end + 1;
    }
    return Number(ans);
}
