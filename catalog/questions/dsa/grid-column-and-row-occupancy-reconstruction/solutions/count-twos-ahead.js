function reconstructOccupancy(columnCounts, top, bottom) {
    const n = columnCounts.length;
    const topRow = new Array(n).fill(0);
    const bottomRow = new Array(n).fill(0);
    for (let i = 0; i < n; i++) {
        if (columnCounts[i] === 2) {
            topRow[i] = 1;
            bottomRow[i] = 1;
            top--;
            bottom--;
        } else if (columnCounts[i] === 1) {
            // Every later column with two houses needs one house from the top row.
            let twosAhead = 0;
            for (let j = i + 1; j < n; j++) {
                if (columnCounts[j] === 2) twosAhead++;
            }
            if (top > twosAhead) {
                topRow[i] = 1;
                top--;
            } else {
                bottomRow[i] = 1;
                bottom--;
            }
        }
    }
    if (top !== 0 || bottom !== 0) return [];
    return [topRow, bottomRow];
}
