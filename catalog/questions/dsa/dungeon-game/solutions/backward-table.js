function calculateMinimumHP(dungeon) {
    const rows = dungeon.length, cols = dungeon[0].length;
    // need[i][j]: least health on arriving at room (i, j) that still gets the hero to the end alive
    const need = Array.from({ length: rows + 1 }, () => new Array(cols + 1).fill(Infinity));
    for (let i = rows - 1; i >= 0; i--) {
        for (let j = cols - 1; j >= 0; j--) {
            const down = need[i + 1][j], right = need[i][j + 1];
            // the last room: only stay alive
            const leave = i === rows - 1 && j === cols - 1 ? 1 : Math.min(down, right);
            const before = leave - dungeon[i][j];  // undo what this room does
            need[i][j] = Math.max(1, before);
        }
    }
    return need[0][0];
}
