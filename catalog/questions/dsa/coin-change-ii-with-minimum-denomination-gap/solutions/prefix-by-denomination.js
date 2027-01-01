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
        // m counts the coins at least gap smaller than ci: the only other coins allowed with ci
        let m = 0;
        while (m < n && c[m] <= ci - gap) m++;
        // row[s]: ways to reach s whose largest coin is ci
        const row = new Array(target + 1).fill(0);
        prefix[i + 1] = [...prefix[i]];
        for (let s = ci; s <= target; s++) {
            const left = s - ci;
            const smaller = prefix[m][left];  // one ci, then only coins far enough below it
            const again = row[left];  // one ci, and ci is still the largest of the rest
            row[s] = (smaller + again) % MOD;
            const without = prefix[i][s];  // no ci at all
            const total = (without + row[s]) % MOD;
            prefix[i + 1][s] = total;
        }
    }
    return prefix[n][target];
}
