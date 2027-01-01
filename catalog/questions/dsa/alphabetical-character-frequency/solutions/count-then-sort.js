function charCounts(s) {
    const counts = new Map();
    for (const c of s) {
        if (c !== ' ') counts.set(c, (counts.get(c) || 0) + 1);
    }
    const order = [...counts.keys()].sort(); // each different character once, lowest code first
    const out = [];
    for (const c of order) {
        out.push(`${c} ${counts.get(c)}`);
    }
    return out;
}
