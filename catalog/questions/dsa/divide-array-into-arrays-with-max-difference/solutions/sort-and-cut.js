function divideArray(nums, k) {
    const values = [...nums].sort((a, b) => a - b);
    const groups = [];
    for (let i = 0; i < values.length; i += 3) {
        // Sorted, the group holding the smallest value is the three smallest; if any split works, this one does.
        if (values[i + 2] - values[i] > k) return [];
        groups.push([values[i], values[i + 1], values[i + 2]]);
    }
    return groups;
}
