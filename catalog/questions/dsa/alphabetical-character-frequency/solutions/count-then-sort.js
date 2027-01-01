function charCounts(s) {
    const counts = new Map();
    for (const c of s) {
        if (c !== ' ') counts.set(c, (counts.get(c) || 0) + 1);
    }
    const order = [...counts.keys()].sort(); // each different character once, lowest code first
    const out = [];
    for (const key of order) {
        out.push(`${key} ${counts.get(key)}`);
    }
    return out;
}
