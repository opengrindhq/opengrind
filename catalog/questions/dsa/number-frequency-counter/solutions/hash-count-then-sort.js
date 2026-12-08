function countFrequencies(nums) {
    const counts = new Map();
    for (const x of nums) counts.set(x, (counts.get(x) || 0) + 1);
    const keys = [...counts.keys()].sort((a, b) => a - b);
    return keys.map(k => k + "->" + counts.get(k));
}
