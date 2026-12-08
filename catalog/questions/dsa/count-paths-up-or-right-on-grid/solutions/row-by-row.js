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
            const fromLeft = j > 0 ? row[j - 1] : 0;
            if (j === n - 1) {
                answer = (answer + start + fromLeft) % MOD;
            } else {
                row[j] = (start + below[j] + fromLeft) % MOD;
            }
        }
        below = row;
    }
    return answer;
}
