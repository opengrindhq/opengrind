function peopleAwareOfSecret(n, delay, forget) {
    const MOD = 1000000007;
    const learned = new Array(n + 1).fill(0);
    const prefix = new Array(n + 1).fill(0);
    learned[1] = 1;
    prefix[1] = 1;
    for (let day = 2; day <= n; day++) {
        if (day - delay >= 1) {
            learned[day] = (prefix[day - delay] - prefix[Math.max(0, day - forget)] + MOD) % MOD;
        }
        prefix[day] = (prefix[day - 1] + learned[day]) % MOD;
    }
    return (prefix[n] - prefix[Math.max(0, n - forget)] + MOD) % MOD;
}
