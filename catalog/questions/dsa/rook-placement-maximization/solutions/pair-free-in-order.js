function placeRooks(n, rooks) {
    const usedRow = new Array(n).fill(false);
    const usedCol = new Array(n).fill(false);
    for (const [row, col] of rooks) {
        usedRow[row] = true;
        usedCol[col] = true;
    }
    const k = n - rooks.length;
    const res = [];
    let r = 0, c = 0;
    for (let i = 0; i < k; i++) {
        while (usedRow[r]) r++;
        while (usedCol[c]) c++;
        res.push([r, c]);
        r++;
        c++;
    }
    return res;
}
