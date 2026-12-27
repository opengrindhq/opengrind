function countRoutes(locations, start, finish, fuel) {
    const MOD = 1000000007;
    const n = locations.length;
    // ways[f][c]: routes from city c to finish that burn at most f fuel.
    const ways = [];
    for (let f = 0; f <= fuel; f++) {
        ways.push(new Array(n).fill(0));
        for (let c = 0; c < n; c++) {
            let total = c === finish ? 1 : 0; // the route that stops here
            for (let j = 0; j < n; j++) {
                const d = Math.abs(locations[c] - locations[j]);
                // d is at least 1, so row f - d is final
                if (j !== c && d <= f) total += ways[f - d][j];
            }
            ways[f][c] = total % MOD;
        }
    }
    return ways[fuel][start];
}
