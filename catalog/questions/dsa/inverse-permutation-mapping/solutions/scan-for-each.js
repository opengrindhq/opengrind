function findPositions(a, b) {
    const result = [];
    for (const value of a) {
        let j = 0;
        while (b[j] !== value) j++;
        const position = j + 1;
        result.push(position);
    }
    return result;
}
