function maxProfitAssignment(difficulty, profit, worker) {
    const jobs = difficulty.map((d, i) => [d, profit[i]]).sort((a, b) => a[0] - b[0]);
    const best = [];
    let top = 0;
    for (const job of jobs) {
        top = Math.max(top, job[1]);
        best.push(top);
    }
    let total = 0;
    for (const ability of worker) {
        // Find the first position whose difficulty is above the ability.
        let lo = 0, hi = jobs.length;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (jobs[mid][0] <= ability) lo = mid + 1;
            else hi = mid;
        }
        if (lo > 0) total += best[lo - 1];
    }
    return total;
}
