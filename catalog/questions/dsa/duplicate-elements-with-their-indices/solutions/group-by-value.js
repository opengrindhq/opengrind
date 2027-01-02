function groupDuplicateIndices(nums) {
    const positions = new Map();
    nums.forEach((value, i) => {
        if (!positions.has(value)) positions.set(value, []);
        positions.get(value).push(i);
    });
    const keys = [...positions.keys()].sort((a, b) => a - b);
    const rows = [];
    for (const key of keys) {
        const spots = positions.get(key);
        if (spots.length > 1) rows.push([key, ...spots]);
    }
    return rows;
}
