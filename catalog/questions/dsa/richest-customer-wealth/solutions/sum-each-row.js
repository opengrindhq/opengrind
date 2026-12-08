function maximumWealth(accounts) {
    let best = 0;
    for (const row of accounts) {
        let total = 0;
        for (const balance of row) {
            total += balance;
        }
        best = Math.max(best, total);
    }
    return best;
}
