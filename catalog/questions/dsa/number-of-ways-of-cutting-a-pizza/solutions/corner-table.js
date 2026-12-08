function ways(pizza, k) {
    const MOD = 1000000007;
    const rows = pizza.length;
    const cols = pizza[0].length;
    // prefix[r][c] counts the apples in rows [0, r) and columns [0, c).
    const prefix = Array.from({ length: rows + 1 }, () => new Array(cols + 1).fill(0));
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            prefix[r + 1][c + 1] = prefix[r][c + 1] + prefix[r + 1][c] - prefix[r][c] + (pizza[r][c] === "A" ? 1 : 0);
        }
    }
    const has = (r1, c1, r2, c2) => prefix[r2][c2] - prefix[r1][c2] - prefix[r2][c1] + prefix[r1][c1] > 0;
    // dp[p][r][c]: ways to cut the piece from row r, column c down to the bottom-right corner into p pieces.
    const dp = [];
    for (let p = 0; p <= k; p++) {
        dp.push(Array.from({ length: rows }, () => new Array(cols).fill(0)));
    }
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            dp[1][r][c] = has(r, c, rows, cols) ? 1 : 0;
        }
    }
    for (let p = 2; p <= k; p++) {
        for (let r = 0; r < rows; r++) {
            for (let c = 0; c < cols; c++) {
                let total = 0;
                for (let x = r + 1; x < rows; x++) if (has(r, c, x, cols)) total += dp[p - 1][x][c];
                for (let y = c + 1; y < cols; y++) if (has(r, c, rows, y)) total += dp[p - 1][r][y];
                dp[p][r][c] = total % MOD;
            }
        }
    }
    return dp[k][0][0];
}
