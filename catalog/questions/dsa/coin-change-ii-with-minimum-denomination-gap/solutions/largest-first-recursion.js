const MOD = 1000000007;

function countGappedCombinations(coins, target, gap) {
    // Ways to pay `rest` after paying the coins `before` and then `last` (0 for none yet).
    function build(rest, before, last) {
        const differ = before - last;
        if (before > 0 && 0 < differ && differ < gap) {
            return 0;  // two denominations too close together
        }
        if (rest === 0) {
            return 1;
        }
        let ways = 0;
        for (const coin of coins) {
            // Largest coin first: never pay a coin bigger than the one before it.
            if (coin <= rest && (last === 0 || coin <= last)) {
                const left = rest - coin;
                ways += build(left, last, coin);
            }
        }
        return ways % MOD;
    }
    return build(target, 0, 0);
}
