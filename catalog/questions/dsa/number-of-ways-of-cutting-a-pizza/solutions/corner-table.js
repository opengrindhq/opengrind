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
    // Apples in rows [r1, r2) and columns [c1, c2), from four boxes of prefix.
    const apples = (r1, c1, r2, c2) => prefix[r2][c2] - prefix[r1][c2] - prefix[r2][c1] + prefix[r1][c1];
    // dp[p][r][c]: ways to cut the piece from row r, column c down to the bottom-right corner into p pieces.
    const dp = [];
    for (let p = 0; p <= k; p++) {
        dp.push(Array.from({ length: rows }, () => new Array(cols).fill(0)));
    }
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            const held = apples(r, c, rows, cols);
            dp[1][r][c] = held > 0 ? 1 : 0;
        }
    }
    for (let p = 2; p <= k; p++) {
        for (let r = 0; r < rows; r++) {
            for (let c = 0; c < cols; c++) {
                let below = 0;  // ways that start with a horizontal cut
                for (let x = r + 1; x < rows; x++) if (apples(r, c, x, cols) > 0) below += dp[p - 1][x][c];
                let beside = 0;  // ways that start with a vertical cut
                for (let y = c + 1; y < cols; y++) if (apples(r, c, rows, y) > 0) beside += dp[p - 1][r][y];
                const total = below + beside;
                dp[p][r][c] = total % MOD;
            }
        }
    }
    return dp[k][0][0];
}
