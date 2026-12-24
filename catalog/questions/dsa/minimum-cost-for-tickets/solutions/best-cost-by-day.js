function mincostTickets(days, costs) {
    const last = days[days.length - 1];
    const travel = new Set(days);
    const best = new Array(last + 1).fill(0);
    for (let day = 1; day <= last; day++) {
        if (!travel.has(day)) {
            best[day] = best[day - 1];
            continue;
        }
        // A pass that ends today leaves only the days before it to pay for. Before day 1 there is nothing to pay.
        const beforeDay = day - 1;
        const beforeWeek = Math.max(0, day - 7);
        const beforeMonth = Math.max(0, day - 30);
        const withDay = best[beforeDay] + costs[0];
        const withWeek = best[beforeWeek] + costs[1];
        const withMonth = best[beforeMonth] + costs[2];
        const cheapest = Math.min(withDay, withWeek, withMonth);
        best[day] = cheapest;
    }
    return best[last];
}
