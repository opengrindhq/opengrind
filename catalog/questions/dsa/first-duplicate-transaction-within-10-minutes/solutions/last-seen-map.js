function firstDuplicateWithin(ids, times) {
    const last = new Map(); // ID -> the time of its latest use so far
    for (let i = 0; i < ids.length; i++) {
        const x = ids[i], t = times[i];
        const before = last.get(x);
        if (before !== undefined) {
            const gap = t - before;
            if (gap <= 10) {
                return String(x);
            }
        }
        // Later transactions are closer to t than to any older use of x.
        last.set(x, t);
    }
    return "NONE";
}
