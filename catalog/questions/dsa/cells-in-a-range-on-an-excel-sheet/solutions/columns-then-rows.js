function cellsInRange(s) {
    const firstCol = s.charCodeAt(0), firstRow = Number(s[1]);
    const lastCol = s.charCodeAt(3), lastRow = Number(s[4]);
    const cells = [];
    for (let col = firstCol; col <= lastCol; col++) {
        const letter = String.fromCharCode(col);
        for (let row = firstRow; row <= lastRow; row++) {
            const cell = letter + row;
            cells.push(cell);
        }
    }
    return cells;
}
