function reconstructOccupancy(columnCounts, top, bottom) {
    const n = columnCounts.length;
    const topRow = new Array(n).fill(0);
    const bottomRow = new Array(n).fill(0);
    const singles = [];
    for (let i = 0; i < n; i++) {
        if (columnCounts[i] === 2) {
            topRow[i] = 1;
            bottomRow[i] = 1;
            top--;
            bottom--;
        } else if (columnCounts[i] === 1) {
            singles.push(i);
        }
    }
    if (top < 0 || bottom < 0 || top + bottom !== singles.length) return [];
    for (let k = 0; k < singles.length; k++) {
        if (k < top) topRow[singles[k]] = 1;
        else bottomRow[singles[k]] = 1;
    }
    return [topRow, bottomRow];
}
