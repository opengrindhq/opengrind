function stoneGame(piles) {
    const n = piles.length;
    // best[i][j]: the most the player to move can finish ahead by on the stretch piles[i..j].
    const best = Array.from({ length: n }, () => new Array(n).fill(0));
    for (let i = 0; i < n; i++) {
        best[i][i] = piles[i];
    }
    for (let length = 2; length <= n; length++) {
        for (let i = 0; i + length <= n; i++) {
            const j = i + length - 1;
            // After a take, the other player moves next, and their lead on the rest counts against this one.
            const afterLeft = best[i + 1][j];
            const afterRight = best[i][j - 1];
            const takeLeft = piles[i] - afterLeft;
            const takeRight = piles[j] - afterRight;
            best[i][j] = Math.max(takeLeft, takeRight);
        }
    }
    return best[0][n - 1] > 0;
}
