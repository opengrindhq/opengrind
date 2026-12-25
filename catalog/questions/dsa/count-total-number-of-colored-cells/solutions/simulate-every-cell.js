function coloredCells(n) {
    const sides = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    // Each cell is kept as the text "row,column", because a Set compares arrays by identity.
    const blue = new Set(["0,0"]);
    for (let i = 0; i < n - 1; i++) {
        const newCells = new Set();
        for (const key of blue) {
            const [r, c] = key.split(",").map(Number);
            for (const [dr, dc] of sides) {
                const cell = `${r + dr},${c + dc}`;
                if (!blue.has(cell)) newCells.add(cell);
            }
        }
        for (const cell of newCells) blue.add(cell);
    }
    return blue.size;
}
