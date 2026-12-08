function shiftTimeline(names, starts, ends) {
    const changes = new Map();
    const bump = (t, name, d) => {
        if (!changes.has(t)) changes.set(t, new Map());
        const m = changes.get(t);
        m.set(name, (m.get(name) || 0) + d);
    };
    for (let i = 0; i < names.length; i++) {
        bump(starts[i], names[i], 1);
        bump(ends[i], names[i], -1);
    }
    const times = [...changes.keys()].sort((a, b) => a - b);
    const active = new Map();
    const out = [];
    for (let idx = 0; idx < times.length; idx++) {
        const t = times[idx];
        for (const [name, d] of changes.get(t)) {
            const c = (active.get(name) || 0) + d;
            if (c === 0) active.delete(name);
            else active.set(name, c);
        }
        if (idx + 1 < times.length && active.size > 0) {
            const list = [];
            for (const [name, c] of active) {
                for (let k = 0; k < c; k++) list.push(name);
            }
            list.sort();
            out.push(`${t} ${times[idx + 1]} ${list.join(',')}`);
        }
    }
    return out;
}
