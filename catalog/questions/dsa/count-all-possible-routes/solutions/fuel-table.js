function countRoutes(locations, start, finish, fuel) {
    const MOD = 1000000007;
    const n = locations.length;
    const ways = [];
    for (let f = 0; f <= fuel; f++) {
        const row = new Array(n).fill(0);
        for (let c = 0; c < n; c++) {
            let total = c === finish ? 1 : 0;
            for (let j = 0; j < n; j++) {
                const d = Math.abs(locations[c] - locations[j]);
                if (j !== c && d <= f) total += ways[f - d][j];
            }
            row[c] = total % MOD;
        }
        ways.push(row);
    }
    return ways[fuel][start];
}
