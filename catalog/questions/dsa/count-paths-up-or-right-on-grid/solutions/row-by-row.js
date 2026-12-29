function countPaths(grid) {
    const n = grid.length;
    const MOD = 1000000007;
    let below = new Array(n).fill(0);
    let answer = 0;
    for (let i = n - 1; i >= 0; i--) {
        const row = new Array(n).fill(0);
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === '#') continue;
            const start = i === n - 1 ? 1 : 0;
            const fromBelow = below[j];
            const fromLeft = j > 0 ? row[j - 1] : 0;
            const paths = (start + fromBelow + fromLeft) % MOD;
            if (j === n - 1) {
                // Paths stop here: add them to the answer, and leave row[j] at 0 so none climb on.
                answer = (answer + paths) % MOD;
            } else {
                row[j] = paths;
            }
        }
        below = row;
    }
    return answer;
}
