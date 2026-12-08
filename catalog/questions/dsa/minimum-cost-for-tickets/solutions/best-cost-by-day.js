function mincostTickets(days, costs) {
    const last = days[days.length - 1];
    const travel = new Set(days);
    const best = new Array(last + 1).fill(0);
    for (let day = 1; day <= last; day++) {
        if (!travel.has(day)) {
            best[day] = best[day - 1];
            continue;
        }
        best[day] = Math.min(
            best[day - 1] + costs[0],
            best[Math.max(0, day - 7)] + costs[1],
            best[Math.max(0, day - 30)] + costs[2]
        );
    }
    return best[last];
}
