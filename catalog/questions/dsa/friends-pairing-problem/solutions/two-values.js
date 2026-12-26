function countPairings(n) {
    const MOD = 1000000007;
    let prev = 1, cur = 1;  // counts for 0 and 1 friends
    for (let k = 2; k <= n; k++) {
        const partners = k - 1;  // who friend k could pair with
        const ways = (cur + partners * prev) % MOD;
        prev = cur;
        cur = ways;
    }
    return cur;
}
