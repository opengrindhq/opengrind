function countPairings(n) {
    const MOD = 1000000007;
    if (n <= 1) return 1;  // nobody: do nothing. One friend: single.
    let ways = 0;
    for (const group of [1, 2]) {  // the last friend is single, or in a pair
        const choices = group === 1 ? 1 : n - 1;  // a pair needs a partner
        const left = n - group;
        const rest = countPairings(left);
        const total = (ways + choices * rest) % MOD;
        ways = total;
    }
    return ways;
}
