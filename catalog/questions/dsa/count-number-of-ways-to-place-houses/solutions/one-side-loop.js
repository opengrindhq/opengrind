function countHousePlacements(n) {
    const MOD = 1000000007;
    // The counts for one side with 0 plots and with 1 plot: no plots is one pattern, one plot is empty or a house.
    let prev = 1, cur = 2;
    for (let plots = 2; plots <= n; plots++) {
        const total = (cur + prev) % MOD;  // the new plot is empty, or has a house
        prev = cur;
        cur = total;
    }
    return Number(BigInt(cur) * BigInt(cur) % BigInt(MOD));  // the square can pass what a plain number holds exactly
}
