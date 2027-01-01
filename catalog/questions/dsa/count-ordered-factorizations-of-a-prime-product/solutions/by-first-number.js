function countFactorizations(nums) {
    const MOD = 1000000007;
    // A divisor of X is one exponent per prime. Read them as digits, nums[0] first, and it gets a code.
    let size = 1;
    for (const a of nums) size *= a + 1;
    const split = (code) => {
        const exponents = [];
        for (const a of nums) {
            exponents.push(code % (a + 1));
            code = Math.floor(code / (a + 1));
        }
        return exponents;
    };
    const divisors = [];
    for (let code = 0; code < size; code++) divisors.push(split(code));
    // count[code]: ordered sequences whose product is that divisor. The empty sequence makes 1.
    const count = new Array(size).fill(0);
    count[0] = 1;
    for (let code = 1; code < size; code++) {
        const have = divisors[code];
        let total = 0;
        // The first number takes something, so what is left is a smaller divisor of this one.
        for (let left = 0; left < code; left++) {
            if (divisors[left].every((e, i) => e <= have[i])) total = (total + count[left]) % MOD;
        }
        count[code] = total;
    }
    return count[size - 1];
}
