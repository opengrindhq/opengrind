function maxProfitAssignment(difficulty, profit, worker) {
    let total = 0;
    for (const ability of worker) {
        let best = 0;
        for (let i = 0; i < difficulty.length; i++) {
            if (difficulty[i] <= ability) best = Math.max(best, profit[i]);
        }
        total += best;
    }
    return total;
}
