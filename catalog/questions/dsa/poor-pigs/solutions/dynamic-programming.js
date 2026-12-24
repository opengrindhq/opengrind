function poorPigs(buckets, minutesToDie, minutesToTest) {
    const rounds = Math.floor(minutesToTest / minutesToDie);
    if (buckets <= 1) return 0;

    const maxP = 15; // one round is the worst case, and 2^15 is far past 1000 buckets
    // dp[p][r]: the most buckets p pigs can settle in r rounds
    const dp = Array.from({ length: maxP + 1 }, () => new Array(rounds + 1).fill(1));

    for (let r = 1; r <= rounds; r++) {
        const rest = r - 1; // rounds left after this one
        for (let p = 1; p <= maxP; p++) {
            let sum = 0;
            let ways = 1; // ways to pick the k pigs that die
            for (let k = 0; k <= p; k++) {
                sum += ways * dp[p - k][rest];
                ways = (ways * (p - k)) / (k + 1);
            }
            dp[p][r] = sum;
        }
    }

    for (let p = 0; p <= maxP; p++) {
        if (dp[p][rounds] >= buckets) return p;
    }
    return maxP;
}
