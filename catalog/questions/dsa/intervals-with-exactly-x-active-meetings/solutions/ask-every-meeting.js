function exactActiveWindows(meetings, x) {
    const moments = new Set();
    for (const [start, end] of meetings) {
        moments.add(start);
        moments.add(end);
    }
    const times = [...moments].sort((a, b) => a - b);
    const result = [];
    for (let i = 0; i + 1 < times.length; i++) {
        const t = times[i];
        const nxt = times[i + 1];
        let count = 0;
        for (const [start, end] of meetings) {
            if (start <= t && t < end) count++;
        }
        if (count === x) {
            const last = result[result.length - 1];
            if (last && last[1] === t) last[1] = nxt;
            else result.push([t, nxt]);
        }
    }
    return result;
}
