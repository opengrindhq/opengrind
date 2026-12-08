function numberOfStableArrays(zero, one, limit) {
    const MOD = 1000000007;
    const grid = () => Array.from({ length: zero + 1 }, () => new Array(one + 1).fill(0));
    const end0 = grid(), end1 = grid(), col1 = grid(), row0 = grid();
    for (let i = 0; i <= zero; i++) {
        for (let j = 0; j <= one; j++) {
            if (i > 0) {
                const back = Math.min(i, limit);
                let s = col1[i - 1][j] - (i - back - 1 >= 0 ? col1[i - back - 1][j] : 0);
                if (j === 0 && i <= limit) s += 1;
                end0[i][j] = ((s % MOD) + MOD) % MOD;
            }
            if (j > 0) {
                const back = Math.min(j, limit);
                let s = row0[i][j - 1] - (j - back - 1 >= 0 ? row0[i][j - back - 1] : 0);
                if (i === 0 && j <= limit) s += 1;
                end1[i][j] = ((s % MOD) + MOD) % MOD;
            }
            col1[i][j] = ((i > 0 ? col1[i - 1][j] : 0) + end1[i][j]) % MOD;
            row0[i][j] = ((j > 0 ? row0[i][j - 1] : 0) + end0[i][j]) % MOD;
        }
    }
    return (end0[zero][one] + end1[zero][one]) % MOD;
}
