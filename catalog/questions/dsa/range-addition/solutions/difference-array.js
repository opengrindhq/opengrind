function applyRangeUpdates(length, updates) {
    const diff = new Array(length + 1).fill(0);
    for (const [start, end, inc] of updates) {
        const past = end + 1;
        diff[start] += inc;
        diff[past] -= inc;
    }
    const out = new Array(length);
    let running = 0;
    for (let i = 0; i < length; i++) {
        running += diff[i];
        out[i] = running;
    }
    return out;
}
