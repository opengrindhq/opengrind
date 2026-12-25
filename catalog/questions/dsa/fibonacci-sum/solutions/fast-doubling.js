function fibRangeSum(n, m) {
    const MOD = 1000000007n;
    const fibPair = (k) => {
        let a = 0n;
        let b = 1n;
        let position = 0; // a is fib(position), b is fib(position+1)
        for (let i = 31; i >= 0; i--) {
            const c = a * ((2n * b - a + MOD) % MOD) % MOD;
            const d = (a * a + b * b) % MOD;
            if ((k >> i) & 1) {
                a = d;
                b = (c + d) % MOD;
            } else {
                a = c;
                b = d;
            }
            position = 2 * position + ((k >> i) & 1);
        }
        return [a, b];
    };
    const fibM2 = fibPair(m + 1)[1];
    const fibN1 = fibPair(n)[1];
    const answer = (((fibM2 - fibN1) % MOD) + MOD) % MOD;
    return Number(answer);
}
