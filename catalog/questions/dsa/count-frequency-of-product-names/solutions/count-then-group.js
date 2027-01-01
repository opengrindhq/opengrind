function countByFrequency(names) {
    const counts = new Map();
    for (const name of names) counts.set(name, (counts.get(name) || 0) + 1);
    const groups = new Map();
    for (const [unique, count] of counts) {
        if (!groups.has(count)) groups.set(count, []);
        groups.get(count).push(unique);
    }
    const result = [];
    for (const times of [...groups.keys()].sort((a, b) => a - b)) {
        result.push(groups.get(times).sort());
    }
    return result;
}
