function concatenatedBinary(n) {
    const MOD = 1000000007;
    let result = 0;
    for (let i = 1; i <= n; i++) {
        const width = i.toString(2).length;
        // Multiplying, not <<, because << would cut the value to 32 bits.
        const shifted = result * 2 ** width;
        result = (shifted + i) % MOD;
    }
    return result;
}
