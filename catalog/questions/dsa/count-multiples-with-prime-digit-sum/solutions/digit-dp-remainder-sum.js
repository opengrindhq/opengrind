function countPrimeDigitMultiples(a, b, k) {
    const prime = new Array(91).fill(false);
    for (const p of [2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47, 53, 59, 61, 67, 71, 73, 79, 83, 89]) prime[p] = true;
    const memo = new Map();

    function ways(left, rem, s) {
        if (left === 0) return (rem === 0 && prime[s]) ? 1 : 0;
        const key = (left * k + rem) * 91 + s;
        if (memo.has(key)) return memo.get(key);
        let total = 0;
        for (let d = 0; d <= 9; d++) total += ways(left - 1, (rem * 10 + d) % k, s + d);
        memo.set(key, total);
        return total;
    }

    function upto(x) {
        const digits = String(x);
        const n = digits.length;
        let total = 0;
        let rem = 0, s = 0;
        for (let i = 0; i < n; i++) {
            const c = digits.charCodeAt(i) - 48;
            for (let d = 0; d < c; d++) total += ways(n - i - 1, (rem * 10 + d) % k, s + d);
            rem = (rem * 10 + c) % k;
            s += c;
        }
        if (rem === 0 && prime[s]) total++;
        return total;
    }

    return upto(b) - upto(a - 1);
}
