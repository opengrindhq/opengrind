function divideArray(nums, k) {
    const values = [...nums].sort((a, b) => a - b);
    const groups = [];
    for (let i = 0; i < values.length; i += 3) {
        // The smallest value left goes with the two next smallest: if any split works, this one does.
        const span = values[i + 2] - values[i];
        if (span > k) return [];
        groups.push([values[i], values[i + 1], values[i + 2]]);
    }
    return groups;
}
