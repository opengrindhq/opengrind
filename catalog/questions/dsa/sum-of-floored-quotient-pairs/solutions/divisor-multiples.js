function sumOfFlooredPairs(nums) {
    const MOD = 1000000007;
    let top = 0;
    for (const x of nums) if (x > top) top = x;
    const count = new Array(top + 2).fill(0);
    const atLeast = new Array(top + 2).fill(0);
    for (const x of nums) count[x]++;
    for (let m = top; m >= 1; m--) {
        const above = atLeast[m + 1];
        atLeast[m] = above + count[m];
    }
    let total = 0;
    for (let d = 1; d <= top; d++) {
        const copies = count[d];
        if (copies === 0) continue;
        // The quotient x / d is how many multiples of d are at most x, so all the quotients by d
        // add up to the numbers that reach each multiple.
        let s = 0;
        for (let multiple = d; multiple <= top; multiple += d) {
            const reached = atLeast[multiple];
            s += reached;
        }
        const share = (copies * s) % MOD;
        total = (total + share) % MOD;
    }
    return total;
}
