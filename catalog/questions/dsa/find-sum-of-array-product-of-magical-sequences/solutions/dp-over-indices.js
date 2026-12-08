function magicalProductSum(m, k, nums) {
    const MOD = 1000000007n;
    const power = (base, exp) => {
        let b = BigInt(base) % MOD;
        let e = BigInt(exp);
        let r = 1n;
        while (e > 0n) {
            if (e & 1n) r = r * b % MOD;
            b = b * b % MOD;
            e >>= 1n;
        }
        return r;
    };
    const popcount = (x) => {
        let c = 0;
        while (x > 0) {
            c += x & 1;
            x >>= 1;
        }
        return c;
    };
    const fact = [1n];
    for (let i = 1; i <= m; i++) fact.push(fact[i - 1] * BigInt(i) % MOD);
    const emptyTable = () => Array.from({ length: m + 1 }, () =>
        Array.from({ length: m + 1 }, () => new Array(k + 1).fill(0n)));
    // dp[picked][carry][bits]
    let dp = emptyTable();
    dp[0][0][0] = 1n;
    for (const value of nums) {
        const weight = [];
        for (let c = 0; c <= m; c++) weight.push(power(value, c) * power(fact[c], MOD - 2n) % MOD);
        const nxt = emptyTable();
        for (let picked = 0; picked <= m; picked++)
            for (let carry = 0; carry <= m; carry++)
                for (let bits = 0; bits <= k; bits++) {
                    const w = dp[picked][carry][bits];
                    if (w === 0n) continue;
                    for (let c = 0; picked + c <= m; c++) {
                        const total = carry + c;
                        const newBits = bits + (total & 1);
                        if (newBits > k) continue;
                        nxt[picked + c][total >> 1][newBits] = (nxt[picked + c][total >> 1][newBits] + w * weight[c]) % MOD;
                    }
                }
        dp = nxt;
    }
    let result = 0n;
    for (let carry = 0; carry <= m; carry++)
        for (let bits = 0; bits <= k; bits++)
            if (bits + popcount(carry) === k) result = (result + dp[m][carry][bits]) % MOD;
    return Number(result * fact[m] % MOD);
}
