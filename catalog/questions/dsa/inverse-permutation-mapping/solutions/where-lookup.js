function findPositions(a, b) {
    const n = b.length;
    const where = new Array(n + 1).fill(0);
    for (let j = 0; j < n; j++) where[b[j]] = j + 1;
    return a.map(value => where[value]);
}
