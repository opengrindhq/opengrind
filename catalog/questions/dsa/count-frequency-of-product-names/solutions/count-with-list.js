function countByFrequency(names) {
    const distinct = [...new Set(names)]; // each name once, in the order first seen
    const groups = new Map();
    for (const name of distinct) {
        let count = 0;
        for (const other of names) {
            if (other === name) count++;
        }
        if (!groups.has(count)) groups.set(count, []);
        groups.get(count).push(name);
    }
    const result = [];
    for (const times of [...groups.keys()].sort((a, b) => a - b)) {
        result.push(groups.get(times).sort());
    }
    return result;
}
