function charCounts(s) {
    const counts = new Map();
    for (const c of s) {
        if (c !== ' ') counts.set(c, (counts.get(c) || 0) + 1);
    }
    return [...counts.keys()].sort().map(c => `${c} ${counts.get(c)}`);
}
