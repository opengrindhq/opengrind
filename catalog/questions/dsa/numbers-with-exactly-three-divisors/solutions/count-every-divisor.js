function numbersWithThreeDivisors(n) {
    const result = [];
    for (let k = 1; k <= n; k++) {
        const divisors = [];
        for (let d = 1; d <= k; d++) {
            if (k % d === 0) divisors.push(d);
        }
        const count = divisors.length;
        if (count === 3) result.push(k);
    }
    return result;
}
