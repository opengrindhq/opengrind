function countPaths(grid) {
    const n = grid.length;
    const last = n - 1;
    const MOD = 1000000007;

    // How many ways to go on from this empty cell until the path stops.
    function walk(row, col) {
        if (col === last) return 1; // the rightmost column: the path stops here
        let paths = 0;
        if (row > 0 && grid[row - 1][col] === '.') paths += walk(row - 1, col);
        if (grid[row][col + 1] === '.') paths += walk(row, col + 1);
        return paths % MOD;
    }

    let answer = 0;
    for (let start = 0; start < n; start++) {
        if (grid[last][start] === '.') answer = (answer + walk(last, start)) % MOD;
    }
    return answer;
}
