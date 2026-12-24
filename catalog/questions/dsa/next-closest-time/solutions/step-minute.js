function nextClosestTime(time) {
    const allowed = new Set(time.replace(":", ""));
    const now = Number(time.slice(0, 2)) * 60 + Number(time.slice(3));
    for (let step = 1; step <= 1440; step++) {
        const t = (now + step) % 1440;
        const hh = String(Math.floor(t / 60)).padStart(2, "0");
        const mm = String(t % 60).padStart(2, "0");
        const text = `${hh}:${mm}`;
        if ([...hh + mm].every((ch) => allowed.has(ch))) return text;
    }
    return time;
}
