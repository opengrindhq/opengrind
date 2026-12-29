function productQueries(n, queries) {
    const MOD = 1000000007n;
    // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
    const exponents = [];
    for (let i = 0; (n >> i) > 0; i++) {
        const bit = (n >> i) & 1;
        if (bit) exponents.push(i);
    }
    // totals[k] is the sum of the exponents of the first k powers.
    const totals = [0];
    for (const e of exponents) totals.push(totals[totals.length - 1] + e);
    const answers = [];
    for (const [left, right] of queries) {
        const throughRight = totals[right + 1];
        const beforeLeft = totals[left];
        const exponent = throughRight - beforeLeft;
        answers.push(powerOfTwo(exponent, MOD));
    }
    return answers;
}

// 2^exponent modulo mod, squaring the base once for each bit of the exponent.
// BigInt, because a product of two remainders can pass 2^53.
function powerOfTwo(exponent, mod) {
    let result = 1n, base = 2n;
    while (exponent > 0) {
        if (exponent & 1) result = (result * base) % mod;
        base = (base * base) % mod;
        exponent >>= 1;
    }
    return Number(result);
}
