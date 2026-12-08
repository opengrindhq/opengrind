function maxVacationDays(flights, days) {
    const n = days.length, k = days[0].length;
    const unreachable = -1;
    let total = new Array(n).fill(unreachable);
    total[0] = 0;
    for (let week = 0; week < k; week++) {
        const now = new Array(n).fill(unreachable);
        for (let here = 0; here < n; here++) {
            if (total[here] === unreachable) continue;
            for (let there = 0; there < n; there++) {
                if (there === here || flights[here][there] === 1) {
                    now[there] = Math.max(now[there], total[here] + days[there][week]);
                }
            }
        }
        total = now;
    }
    return Math.max(...total);
}
