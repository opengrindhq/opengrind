function productQueries(n, queries) {
    const MOD = 1000000007n;
    // Bit i of n is set exactly when 2^i is one of the powers, and they come out in increasing order.
    // BigInt, because a product of two values below MOD can pass 2^53.
    const powers = [];
    for (let i = 0; (n >> i) > 0; i++) {
        if ((n >> i) & 1) powers.push(BigInt(1 << i));
    }
    const answers = [];
    for (const [left, right] of queries) {
        let product = 1n;
        for (let j = left; j <= right; j++) {
            const power = powers[j];
            product = (product * power) % MOD;
        }
        answers.push(Number(product));
    }
    return answers;
}
