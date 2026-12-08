function countCells(n, q) {
    const low = Math.max(1, q - n);
    const high = Math.min(n, q - 1);
    return high - low + 1;
}
