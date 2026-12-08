function cellsInRange(s) {
    const cells = [];
    for (let col = s.charCodeAt(0); col <= s.charCodeAt(3); col++) {
        for (let row = Number(s[1]); row <= Number(s[4]); row++) {
            cells.push(String.fromCharCode(col) + row);
        }
    }
    return cells;
}
