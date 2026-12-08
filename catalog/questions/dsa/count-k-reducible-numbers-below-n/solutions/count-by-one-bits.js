/**
 * @param {string} s
 * @param {number} k
 * @return {number}
 */
function countKReducibleNumbers(s, k) {
    const MOD = 1000000007;
    const L = s.length;
    const popcount = (x) => {
        let c = 0;
        for (; x > 0; x >>= 1) c += x & 1;
        return c;
    };
    // steps[c]: steps a count c needs to reach 1 (1 needs none).
    const steps = new Array(L + 1).fill(0);
    for (let c = 2; c <= L; c++) steps[c] = 1 + steps[popcount(c)];
    // Pascal's triangle of binomial coefficients, modulo MOD.
    const C = [];
    for (let i = 0; i <= L; i++) C.push(new Array(L + 1).fill(0));
    for (let i = 0; i <= L; i++) {
        C[i][0] = 1;
        for (let j = 1; j <= i; j++) C[i][j] = (C[i - 1][j - 1] + C[i - 1][j]) % MOD;
    }
    const counts = new Array(L + 1).fill(0);
    let ones = 0;
    for (let i = 0; i < L; i++) {
        if (s[i] === "1") {
            const rest = L - i - 1;
            for (let t = 0; t <= rest; t++) counts[ones + t] = (counts[ones + t] + C[rest][t]) % MOD;
            ones++;
        }
    }
    let ans = 0;
    for (let c = 1; c <= L; c++) {
        if (steps[c] <= k - 1) ans = (ans + counts[c]) % MOD;
    }
    return ans;
}
