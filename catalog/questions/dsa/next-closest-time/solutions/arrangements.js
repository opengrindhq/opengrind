function nextClosestTime(time) {
    const digits = [time[0], time[1], time[3], time[4]];
    const now = Number(time.slice(0, 2)) * 60 + Number(time.slice(3));
    const pairs = digits.flatMap((a) => digits.map((b) => a + b));
    const hours = pairs.filter((pair) => Number(pair) < 24);
    const minutes = pairs.filter((pair) => Number(pair) < 60);
    let bestGap = 1441, best = time;
    for (const hour of hours)
        for (const minute of minutes) {
            const t = Number(hour) * 60 + Number(minute);
            const ahead = t - now;
            const gap = ahead > 0 ? ahead : ahead + 1440;
            if (gap < bestGap) { bestGap = gap; best = hour + ":" + minute; }
        }
    return best;
}
