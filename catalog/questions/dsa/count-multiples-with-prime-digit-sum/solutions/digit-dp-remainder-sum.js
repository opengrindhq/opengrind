function countPrimeDigitMultiples(a, b, k) {
    const prime = new Array(91).fill(false);
    for (const p of [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89]) prime[p] = true;
    const memo = new Map();

    // How many ways the last `left` digits can finish a start that has remainder rem and digit sum s.
    function ways(left, rem, s) {
        if (left === 0) return (rem === 0 && prime[s]) ? 1 : 0;
        const key = (left * k + rem) * 91 + s;  // one number for all three
        if (memo.has(key)) return memo.get(key);
        let count = 0;
        for (let d = 0; d <= 9; d++) count += ways(left - 1, (rem * 10 + d) % k, s + d);
        memo.set(key, count);
        return count;
    }

    // Count N from 0 to x. Zero never counts, since its digit sum is 0.
    function upto(x) {
        if (x <= 0) return 0;
        const digits = String(x);
        const n = digits.length;
        let total = 0;
        let rem = 0, s = 0;
        for (let i = 0; i < n; i++) {
            const c = digits.charCodeAt(i) - 48;
            // A digit below the bound's digit leaves every later digit free.
            for (let d = 0; d < c; d++) {
                const newRem = (rem * 10 + d) % k;
                const newSum = s + d;
                const found = ways(n - i - 1, newRem, newSum);
                total += found;
            }
            // Then keep the bound's own digit and move on.
            rem = (rem * 10 + c) % k;
            s += c;
        }
        const itself = (rem === 0 && prime[s]) ? 1 : 0;
        return total + itself;
    }

    const upToB = upto(b);
    const belowA = upto(a - 1);
    return upToB - belowA;
}
