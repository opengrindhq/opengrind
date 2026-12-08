function nextClosestTime(time) {
    const digits = [time[0], time[1], time[3], time[4]];
    const now = Number(time.slice(0, 2)) * 60 + Number(time.slice(3));
    let bestGap = 1441, best = now;
    for (const a of digits)
        for (const b of digits)
            for (const c of digits)
                for (const d of digits) {
                    const hour = Number(a + b), minute = Number(c + d);
                    if (hour >= 24 || minute >= 60) continue;
                    const t = hour * 60 + minute;
                    let gap = (((t - now) % 1440) + 1440) % 1440;
                    if (gap === 0) gap = 1440;
                    if (gap < bestGap) { bestGap = gap; best = t; }
                }
    const hh = String(Math.floor(best / 60)).padStart(2, "0");
    const mm = String(best % 60).padStart(2, "0");
    return `${hh}:${mm}`;
}
