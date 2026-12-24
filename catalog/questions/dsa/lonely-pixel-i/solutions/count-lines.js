function countLonelyPixels(picture) {
    const m = picture.length;
    const n = picture[0].length;
    const rowCount = new Array(m).fill(0);
    const colCount = new Array(n).fill(0);
    // First pass: each black pixel adds one to its row and one to its column.
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (picture[i][j] === 'B') {
                rowCount[i]++;
                colCount[j]++;
            }
        }
    }
    // Second pass: a black pixel is lonely when both counts are only itself.
    let total = 0;
    for (let i = 0; i < m; i++) {
        for (let j = 0; j < n; j++) {
            if (picture[i][j] === 'B') {
                const inRow = rowCount[i];
                const inCol = colCount[j];
                if (inRow === 1 && inCol === 1) total++;
            }
        }
    }
    return total;
}
