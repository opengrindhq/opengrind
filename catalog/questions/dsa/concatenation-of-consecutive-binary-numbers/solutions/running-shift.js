function concatenatedBinary(n) {
    const MOD = 1000000007;
    let result = 0;
    for (let i = 1; i <= n; i++) {
        const width = i.toString(2).length;
        result = (result * 2 ** width + i) % MOD;
    }
    return result;
}
