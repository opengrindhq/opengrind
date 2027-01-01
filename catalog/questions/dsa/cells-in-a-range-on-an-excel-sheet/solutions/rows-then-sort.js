function cellsInRange(s) {
    const firstCol = s.charCodeAt(0), firstRow = Number(s[1]);
    const lastCol = s.charCodeAt(3), lastRow = Number(s[4]);
    const cells = [];
    for (let row = firstRow; row <= lastRow; row++) {
        for (let col = firstCol; col <= lastCol; col++) {
            const letter = String.fromCharCode(col);
            const cell = letter + row;
            cells.push(cell);
        }
    }
    // Sorting as text works because every cell is one letter and one digit.
    const ordered = [...cells].sort();
    return ordered;
}
