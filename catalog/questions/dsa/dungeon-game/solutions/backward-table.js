function calculateMinimumHP(dungeon) {
    const rows = dungeon.length, cols = dungeon[0].length;
    // need[i][j]: least health on arriving at room (i, j) that still gets the hero to the end alive
    const need = Array.from({ length: rows + 1 }, () => new Array(cols + 1).fill(Infinity));
    for (let i = rows - 1; i >= 0; i--) {
        for (let j = cols - 1; j >= 0; j--) {
            const leave = i === rows - 1 && j === cols - 1 ? 1 : Math.min(need[i + 1][j], need[i][j + 1]);
            need[i][j] = Math.max(1, leave - dungeon[i][j]);
        }
    }
    return need[0][0];
}
