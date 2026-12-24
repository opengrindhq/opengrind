function jobScheduling(startTime, endTime, profit) {
    const n = startTime.length;
    const order = Array.from({ length: n }, (_, i) => i).sort((a, b) => endTime[a] - endTime[b]);
    const ends = order.map((j) => endTime[j]);

    const best = new Array(n + 1).fill(0);  // best[i]: most profit from the first i jobs in end order
    for (let i = 1; i <= n; i++) {
        const start = startTime[order[i - 1]];
        const gain = profit[order[i - 1]];
        // k: how many of the earlier jobs end by this job's start
        let lo = 0, hi = i - 1;
        while (lo < hi) {
            const mid = (lo + hi) >> 1;
            if (ends[mid] <= start) lo = mid + 1;
            else hi = mid;
        }
        const k = lo;
        const take = best[k] + gain;
        const skip = best[i - 1];
        best[i] = Math.max(take, skip);
    }
    return best[n];
}
