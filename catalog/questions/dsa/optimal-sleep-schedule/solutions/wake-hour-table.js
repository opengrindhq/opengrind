function maxGoodWakeups(hours, low, high, sleeps) {
    // best[hour] is the most good wake-ups among the plans so far that end at this hour, or -1 if none does.
    let best = new Array(hours).fill(-1);
    best[0] = 0;
    for (let night = 0; night < sleeps.length; night++) {
        const full = sleeps[night];
        const before = best;
        best = new Array(hours).fill(-1);
        for (let hour = 0; hour < hours; hour++) {
            if (before[hour] < 0) continue;
            for (const sleep of [full, full - 1]) {
                const wake = (hour + sleep) % hours;
                const gain = wake >= low && wake <= high ? 1 : 0;
                const total = before[hour] + gain;
                const held = best[wake];
                best[wake] = Math.max(held, total);
            }
        }
    }
    return Math.max(...best);
}
