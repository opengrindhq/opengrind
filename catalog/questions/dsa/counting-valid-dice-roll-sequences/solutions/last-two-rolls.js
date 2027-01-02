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
    // allowed[x][y]: 1 when roll y may come right after roll x
    const allowed = Array.from({ length: 7 }, () => new Array(7).fill(0));
    for (let x = 1; x <= 6; x++) {
        for (let y = 1; y <= 6; y++) {
            if (x !== y && coprime(x, y)) allowed[x][y] = 1;
        }
    }
    // pairs[x][y]: sequences whose last two rolls are x, then y
    let pairs = allowed;
    for (let length = 3; length <= n; length++) {
        const col = new Array(7).fill(0);
        for (let y = 1; y <= 6; y++) {
            for (let x = 1; x <= 6; x++) col[y] = (col[y] + pairs[x][y]) % MOD;
        }
        const nxt = Array.from({ length: 7 }, () => new Array(7).fill(0));
        for (let y = 1; y <= 6; y++) {
            for (let w = 1; w <= 6; w++) {
                if (allowed[y][w]) nxt[y][w] = ((col[y] - pairs[w][y]) % MOD + MOD) % MOD;
            }
        }
        pairs = nxt;
    }
    let total = 0;
    for (let x = 1; x <= 6; x++) {
        for (let y = 1; y <= 6; y++) total = (total + pairs[x][y]) % MOD;
    }
    return total;
}
