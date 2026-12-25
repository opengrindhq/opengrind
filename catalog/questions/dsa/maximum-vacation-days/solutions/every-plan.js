function maxVacationDays(flights, days) {
    const n = days.length, k = days[0].length;
    // The most vacation days from this week to the end, standing in `city` on its Monday.
    function bestFrom(city, week) {
        if (week === k) return 0;
        const totals = [];
        for (let there = 0; there < n; there++) {
            if (there === city || flights[city][there] === 1) {
                const gain = days[there][week];
                const rest = bestFrom(there, week + 1);
                totals.push(gain + rest);
            }
        }
        const best = Math.max(...totals);
        return best;
    }
    return bestFrom(0, 0);
}
