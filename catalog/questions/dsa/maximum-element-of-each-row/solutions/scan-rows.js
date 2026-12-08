function maxEachRow(grid) {
    const result = [];
    for (const row of grid) {
        let best = row[0];
        for (let j = 1; j < row.length; j++) {
            if (row[j] > best) {
                best = row[j];
            }
        }
        result.push(best);
    }
    return result;
}
