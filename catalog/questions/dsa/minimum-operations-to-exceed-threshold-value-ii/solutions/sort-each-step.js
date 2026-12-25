function minOperations(nums, k) {
    let values = [...nums].sort((a, b) => a - b);
    let ops = 0;
    while (values[0] < k) {
        const x = values[0], y = values[1];
        const merged = 2 * x + y;
        const changed = [...values.slice(2), merged];
        values = changed.sort((a, b) => a - b);
        ops++;
    }
    return ops;
}
