function productQueries(n, queries) {
    const MOD = 1000000007n;
    // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
    const totals = [0];
    for (let i = 0; (n >> i) > 0; i++) {
        if ((n >> i) & 1) totals.push(totals[totals.length - 1] + i);
    }
    return queries.map(([left, right]) => {
        let exponent = totals[right + 1] - totals[left];
        let result = 1n;
        let base = 2n;
        while (exponent > 0) {
            if (exponent & 1) result = (result * base) % MOD;
            base = (base * base) % MOD;
            exponent >>= 1;
        }
        return Number(result);
    });
}
