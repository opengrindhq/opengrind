function exactActiveWindows(meetings, x) {
    const deltas = new Map();
    for (const [start, end] of meetings) {
        deltas.set(start, (deltas.get(start) || 0) + 1);
        deltas.set(end, (deltas.get(end) || 0) - 1);
    }
    const times = [...deltas.keys()].sort((a, b) => a - b);
    const result = [];
    let count = 0;
    for (let i = 0; i + 1 < times.length; i++) {
        const t = times[i];
        const nxt = times[i + 1];
        const change = deltas.get(t);
        count += change;
        if (count === x) {
            const last = result[result.length - 1];
            if (last && last[1] === t) last[1] = nxt;
            else result.push([t, nxt]);
        }
    }
    return result;
}
