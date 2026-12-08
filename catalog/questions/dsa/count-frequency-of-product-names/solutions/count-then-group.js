function countByFrequency(names) {
    const counts = new Map();
    for (const name of names) counts.set(name, (counts.get(name) || 0) + 1);
    const groups = new Map();
    for (const [name, c] of counts) {
        if (!groups.has(c)) groups.set(c, []);
        groups.get(c).push(name);
    }
    const keys = [...groups.keys()].sort((a, b) => a - b);
    return keys.map(c => groups.get(c).sort());
}
