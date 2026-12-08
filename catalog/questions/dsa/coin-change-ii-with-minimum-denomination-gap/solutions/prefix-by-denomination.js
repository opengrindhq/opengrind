const MOD = 1000000007;

function countGappedCombinations(coins, target, gap) {
    const c = [...coins].sort((a, b) => a - b);
    const n = c.length;
    // prefix[j][t]: ways to reach t using only the first j coins, obeying the gap rule
    const prefix = [];
    for (let j = 0; j <= n; j++) prefix.push(new Array(target + 1).fill(0));
    prefix[0][0] = 1;
    for (let i = 0; i < n; i++) {
        const ci = c[i];
        // m counts the coins at least gap smaller than ci: those are the only ones allowed with ci
        let m = 0;
        while (m < n && c[m] <= ci - gap) m++;
        // row[s]: ways to reach s whose largest coin is ci
        const row = new Array(target + 1).fill(0);
        for (let s = ci; s <= target; s++) {
            row[s] = (prefix[m][s - ci] + row[s - ci]) % MOD;
        }
        for (let s = 0; s <= target; s++) {
            prefix[i + 1][s] = (prefix[i][s] + row[s]) % MOD;
        }
    }
    return prefix[n][target] % MOD;
}
