function maxMatrixSum(rowMax, colMax) {
    let top = 0, colTop = 0;
    for (const v of rowMax) top = Math.max(top, v);
    for (const v of colMax) colTop = Math.max(colTop, v);
    if (top !== colTop) return -1;
    const rowCount = new Array(top + 1).fill(0);
    const colCount = new Array(top + 1).fill(0);
    for (const v of rowMax) rowCount[v]++;
    for (const v of colMax) colCount[v]++;
    let rowsAtLeast = rowMax.length, colsAtLeast = colMax.length, total = 0;
    for (let t = 1; t <= top; t++) {
        rowsAtLeast -= rowCount[t - 1];
        colsAtLeast -= colCount[t - 1];
        total += rowsAtLeast * colsAtLeast;
    }
    return total;
}
