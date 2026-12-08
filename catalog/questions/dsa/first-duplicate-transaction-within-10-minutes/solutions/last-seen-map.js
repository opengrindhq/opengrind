function firstDuplicateWithin(ids, times) {
    const last = new Map();
    for (let i = 0; i < ids.length; i++) {
        if (last.has(ids[i]) && times[i] - last.get(ids[i]) <= 10) {
            return String(ids[i]);
        }
        last.set(ids[i], times[i]);
    }
    return "NONE";
}
