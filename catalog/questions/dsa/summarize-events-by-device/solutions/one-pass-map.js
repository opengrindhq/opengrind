function summarizeEvents(deviceIds, timestamps) {
    const latest = new Map();
    const count = new Map();
    for (let i = 0; i < deviceIds.length; i++) {
        const d = deviceIds[i];
        const t = timestamps[i];
        count.set(d, (count.get(d) || 0) + 1);
        if (!latest.has(d) || t > latest.get(d)) {
            latest.set(d, t);
        }
    }
    const out = [];
    for (const [d, t] of latest) {
        out.push(`${d} ${t} ${count.get(d)}`);
    }
    return out;
}
