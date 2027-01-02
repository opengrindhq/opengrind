function findPositions(a, b) {
    const n = b.length;
    const where = new Array(n + 1).fill(0);
    for (let j = 0; j < n; j++) {
        const value = b[j];
        const position = j + 1;
        where[value] = position;
    }
    const result = [];
    for (const wanted of a) {
        const answer = where[wanted];
        result.push(answer);
    }
    return result;
}
