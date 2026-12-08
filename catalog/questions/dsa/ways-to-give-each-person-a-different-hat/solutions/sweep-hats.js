function numberWays(hats) {
    const MOD = 1000000007;
    const n = hats.length;
    const likes = Array.from({length: 41}, () => []);  // hat -> the people who like it
    hats.forEach((options, p) => {
        for (const hat of options) likes[hat].push(p);
    });

    const full = (1 << n) - 1;
    // ways[mask]: ways to hand the hats seen so far to exactly the people in mask
    const ways = new Array(full + 1).fill(0);
    ways[0] = 1;
    for (let hat = 1; hat <= 40; hat++) {
        for (let mask = full; mask >= 0; mask--) {
            if (ways[mask] === 0) continue;
            for (const p of likes[hat]) {
                if (((mask >> p) & 1) === 0) {
                    const next = mask | (1 << p);
                    ways[next] = (ways[next] + ways[mask]) % MOD;
                }
            }
        }
    }
    return ways[full];
}
