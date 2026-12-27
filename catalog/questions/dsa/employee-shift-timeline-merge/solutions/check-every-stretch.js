function shiftTimeline(names, starts, ends) {
    const times = [...new Set(starts.concat(ends))].sort((a, b) => a - b);
    const out = [];
    for (let idx = 0; idx + 1 < times.length; idx++) {
        const t = times[idx];
        const nxt = times[idx + 1];
        const covering = [];
        for (let i = 0; i < names.length; i++) {
            if (starts[i] <= t && nxt <= ends[i]) covering.push(i);
        }
        if (covering.length > 0) {
            const working = covering.map((i) => names[i]).sort();
            out.push(`${t} ${nxt} ${working.join(',')}`);
        }
    }
    return out;
}
