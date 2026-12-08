function countValidThresholds(complexities, a, b) {
    const values = [...complexities].sort((x, y) => x - y);
    return values[b] - values[b - 1];
}
