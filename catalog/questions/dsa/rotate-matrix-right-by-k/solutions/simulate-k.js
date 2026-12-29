function rotateMatrixRight(mat, k) {
    let rows = mat;
    for (let rotation = 1; rotation <= k; rotation++) {
        const moved = rows.map(row => [row[row.length - 1], ...row.slice(0, -1)]);
        rows = moved;
    }
    return rows;
}
