function coinGameWinner(n, a, b) {
    const win = new Array(n + 1).fill(false);
    for (let m = 1; m <= n; m++) {
        for (const move of [1, a, b]) {
            if (move <= m && !win[m - move]) {
                win[m] = true;
                break;
            }
        }
    }
    return win[n] ? 1 : 0;
}
