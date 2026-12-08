function countRollSequences(n) {
    const MOD = 1000000007;
    if (n === 1) return 6;
    const coprime = (x, y) => {
        let a = x, b = y;
        while (b !== 0) {
            const t = a % b;
            a = b;
            b = t;
        }
        return a === 1;
    };
    let pairs = Array.from({ length: 7 }, () => new Array(7).fill(0));
    for (let x = 1; x <= 6; x++) {
        for (let y = 1; y <= 6; y++) {
            if (x !== y && coprime(x, y)) pairs[x][y] = 1;
        }
    }
    for (let step = 0; step < n - 2; step++) {
        const col = new Array(7).fill(0);
        for (let y = 1; y <= 6; y++) {
            for (let x = 1; x <= 6; x++) col[y] = (col[y] + pairs[x][y]) % MOD;
        }
        const next = Array.from({ length: 7 }, () => new Array(7).fill(0));
        for (let y = 1; y <= 6; y++) {
            for (let w = 1; w <= 6; w++) {
                if (w !== y && coprime(y, w)) next[y][w] = ((col[y] - pairs[w][y]) % MOD + MOD) % MOD;
            }
        }
        pairs = next;
    }
    let total = 0;
    for (let x = 1; x <= 6; x++) {
        for (let y = 1; y <= 6; y++) total = (total + pairs[x][y]) % MOD;
    }
    return total;
}
