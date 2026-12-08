function sumOfFlooredPairs(nums) {
    const MOD = 1000000007;
    let top = 0;
    for (const x of nums) if (x > top) top = x;
    const count = new Array(top + 2).fill(0);
    const atLeast = new Array(top + 2).fill(0);
    for (const x of nums) count[x]++;
    for (let m = top; m >= 1; m--) atLeast[m] = atLeast[m + 1] + count[m];
    let total = 0;
    for (let d = 1; d <= top; d++) {
        if (count[d] === 0) continue;
        // Summing the quotient of every number by d counts, for each multiple m of d, the numbers at least m.
        let s = 0;
        for (let m = d; m <= top; m += d) s += atLeast[m];
        total = (total + ((count[d] * s) % MOD)) % MOD;
    }
    return total;
}
