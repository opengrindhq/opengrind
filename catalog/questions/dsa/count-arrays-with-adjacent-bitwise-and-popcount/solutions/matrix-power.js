function countGreatArrays(n, m, k) {
    const MOD = 1000000007n;
    const size = m + 1;
    const c = Array.from({ length: size + 1 }, () => Array(size + 1).fill(0n));
    for (let i = 0; i <= size; i++) {
        c[i][0] = 1n;
        for (let j = 1; j <= i; j++) {
            c[i][j] = (c[i - 1][j - 1] + c[i - 1][j]) % MOD;
        }
    }
    const binom = (a, b) => (b < 0 || b > a ? 0n : c[a][b]);
    const matMul = (a, b) => {
        const res = Array.from({ length: size }, () => Array(size).fill(0n));
        for (let i = 0; i < size; i++)
            for (let mid = 0; mid < size; mid++)
                for (let j = 0; j < size; j++)
                    res[i][j] = (res[i][j] + a[i][mid] * b[mid][j]) % MOD;
        return res;
    };
    const matVec = (a, v) => {
        const out = [];
        for (let i = 0; i < size; i++) {
            let s = 0n;
            for (let j = 0; j < size; j++) s = (s + a[i][j] * v[j]) % MOD;
            out.push(s);
        }
        return out;
    };
    let base = [];
    for (let r = 0; r < size; r++) {
        const row = [];
        for (let q = 0; q < size; q++) row.push(binom(r, k) * binom(m - r, q - k) % MOD);
        base.push(row);
    }
    let ways = Array(size).fill(1n);
    let steps = n - 1;
    while (steps > 0) {
        if (steps % 2 === 1) ways = matVec(base, ways);
        base = matMul(base, base);
        steps = Math.floor(steps / 2);
    }
    let ans = 0n;
    for (let p = 0; p < size; p++) ans = (ans + binom(m, p) * ways[p]) % MOD;
    return Number(ans);
}
