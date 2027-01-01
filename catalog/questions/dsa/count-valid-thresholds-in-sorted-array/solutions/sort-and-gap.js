function countValidThresholds(complexities, a, b) {
    const values = [...complexities].sort((x, y) => x - y);
    const lower = values[b - 1];  // the largest value that must be below X
    const upper = values[b];  // the smallest value that must not be: X may equal it
    const count = upper - lower;
    return count;
}
