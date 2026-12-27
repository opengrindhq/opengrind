function numberWays(hats) {
    const MOD = 1000000007;
    const n = hats.length;
    const likes = Array.from({length: 41}, () => []);  // hat -> the people who like it
    hats.forEach((options, person) => {
        for (const hat of options) likes[hat].push(person);
    });

    const full = (1 << n) - 1;
    // ways[mask]: ways to hand the hats seen so far to exactly the people in mask
    const ways = new Array(full + 1).fill(0);
    ways[0] = 1;
    for (let hat = 1; hat <= 40; hat++) {
        if (likes[hat].length === 0) continue;  // nobody can take it
        // largest first, so ways[mask] doesn't count this hat yet
        for (let mask = full; mask >= 0; mask--) {
            if (ways[mask] === 0) continue;
            for (const person of likes[hat]) {
                if (((mask >> person) & 1) === 0) {
                    const nxt = mask | (1 << person);
                    const before = ways[nxt];
                    const total = (before + ways[mask]) % MOD;
                    ways[nxt] = total;
                }
            }
        }
    }
    return ways[full];
}
