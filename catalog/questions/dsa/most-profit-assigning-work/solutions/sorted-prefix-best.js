function maxProfitAssignment(difficulty, profit, worker) {
    const n = difficulty.length;
    const jobs = difficulty.map((d, i) => [d, profit[i]]).sort((a, b) => a[0] - b[0]);
    // best[i] is the highest profit among the jobs at positions 0 through i.
    const best = [];
    let top = 0;
    for (const job of jobs) {
        top = Math.max(top, job[1]);
        best.push(top);
    }
    let total = 0;
    for (const ability of worker) {
        // Find the first position whose difficulty is above the ability.
        let lo = 0, hi = n;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            const level = jobs[mid][0];
            if (level <= ability) lo = mid + 1;
            else hi = mid;
        }
        // The hardest job this worker can do, or -1 when even the easiest is too hard.
        const last = lo - 1;
        const earned = last >= 0 ? best[last] : 0;
        total += earned;
    }
    return total;
}
