/**
 * @param {number} n
 * @param {number} maxValue
 * @return {number}
 */
function idealArrays(n, maxValue) {
    const MOD = 1000000007;
    const gaps = n - 1;
    // Each rise at least doubles the value, so k rises need 2^k <= maxValue.
    let mostRises = 0;
    while (mostRises < gaps && 2 ** (mostRises + 1) <= maxValue) mostRises++;
    // choose[k] = C(gaps, k), built with Pascal's rule.
    const choose = new Array(mostRises + 1).fill(0);
    choose[0] = 1;
    for (let i = 0; i < gaps; i++) {
        for (let k = mostRises; k >= 1; k--) choose[k] = (choose[k] + choose[k - 1]) % MOD;
    }
    // chains[v]: chains with k rises that end at v.
    let chains = new Array(maxValue + 1).fill(1);
    chains[0] = 0;
    let total = 0;
    for (let k = 0; k <= mostRises; k++) {
        let found = 0;
        for (let v = 1; v <= maxValue; v++) found = (found + chains[v]) % MOD;
        const placings = choose[k];
        // The product can pass 2^53, so multiply as BigInt.
        const arrays = Number((BigInt(found) * BigInt(placings)) % BigInt(MOD));
        total = (total + arrays) % MOD;
        const nxt = new Array(maxValue + 1).fill(0);
        for (let d = 1; d <= maxValue; d++) {
            const c = chains[d];
            if (c === 0) continue;
            // Start at 2d: staying on d is a repeat, not a rise.
            for (let m = 2 * d; m <= maxValue; m += d) {
                const grown = (nxt[m] + c) % MOD;
                nxt[m] = grown;
            }
        }
        chains = nxt;
    }
    return total;
}
