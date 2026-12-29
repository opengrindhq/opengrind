function countHousePlacements(n) {
    const MOD = 1000000007;

    // How many ways the first `plots` plots of one side can be filled.
    function patterns(plots) {
        if (plots === 0) return 1;  // no plot is left to choose for: one finished pattern
        const empty = patterns(plots - 1);               // the last plot is left empty
        const house = patterns(Math.max(plots - 2, 0));  // a house on the last plot, so the plot before it stays empty
        const total = (empty + house) % MOD;
        return total;
    }

    const side = patterns(n);
    return Number(BigInt(side) * BigInt(side) % BigInt(MOD));  // the square can pass what a plain number holds exactly
}
