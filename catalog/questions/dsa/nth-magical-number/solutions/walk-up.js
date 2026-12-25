function nthMagicalNumber(n, a, b) {
    const MOD = 1000000007;
    let x = 0, found = 0;
    while (true) {
        x++;
        const rest_a = x % a, rest_b = x % b;
        if (rest_a === 0 || rest_b === 0) {
            found++;  // once, even when both divide x
            if (found === n) {
                return x % MOD;
            }
        }
    }
}
