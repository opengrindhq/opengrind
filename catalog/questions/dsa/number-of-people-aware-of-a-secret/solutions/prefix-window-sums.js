function peopleAwareOfSecret(n, delay, forget) {
    const MOD = 1000000007;
    // learned[day]: new people that day. prefix[day]: people who have heard it on any day up to this one.
    const learned = new Array(n + 1).fill(0);
    const prefix = new Array(n + 1).fill(0);
    learned[1] = 1;
    prefix[1] = 1;
    for (let day = 2; day <= n; day++) {
        if (day - delay >= 1) {
            // Those who heard it at least `delay` days ago, less those who have forgotten it by today.
            const ready = prefix[day - delay];
            const forgotten = prefix[Math.max(0, day - forget)];
            learned[day] = (ready - forgotten + MOD) % MOD;
        }
        prefix[day] = (prefix[day - 1] + learned[day]) % MOD;
    }
    const forgotten = prefix[Math.max(0, n - forget)];
    const known = (prefix[n] - forgotten + MOD) % MOD;
    return known;
}
