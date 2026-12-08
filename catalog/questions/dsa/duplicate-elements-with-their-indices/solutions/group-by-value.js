function groupDuplicateIndices(nums) {
    const positions = new Map();
    nums.forEach((value, i) => {
        if (!positions.has(value)) positions.set(value, []);
        positions.get(value).push(i);
    });
    const values = [...positions.keys()].sort((a, b) => a - b);
    const rows = [];
    for (const value of values) {
        const idx = positions.get(value);
        if (idx.length > 1) rows.push([value, ...idx]);
    }
    return rows;
}
