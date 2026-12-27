function peopleAwareOfSecret(n, delay, forget) {
    const MOD = 1000000007;
    // learned[day]: people who first hear the secret that day.
    const learned = new Array(n + 1).fill(0);
    learned[1] = 1;
    for (let day = 2; day <= n; day++) {
        // The groups telling today heard it on the days from first to last.
        const first = Math.max(1, day - forget + 1);
        const last = day - delay;
        let tellers = 0;
        for (let heard = first; heard <= last; heard++) {
            tellers += learned[heard];
        }
        learned[day] = tellers % MOD;
    }
    // Still holding it once day n has ended: the groups that heard it on the last `forget` days.
    let known = 0;
    for (let heard = Math.max(1, n - forget + 1); heard <= n; heard++) {
        known += learned[heard];
    }
    return known % MOD;
}
