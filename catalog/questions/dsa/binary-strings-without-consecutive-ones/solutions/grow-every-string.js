function countBinaryStrings(n) {
    const MOD = 1000000007;
    let strings = ["0", "1"];
    for (let length = 2; length <= n; length++) {
        const withZero = strings.map((s) => s + "0");
        const withOne = strings.filter((s) => s.endsWith("0")).map((s) => s + "1");
        strings = withZero.concat(withOne);
    }
    return strings.length % MOD;
}
