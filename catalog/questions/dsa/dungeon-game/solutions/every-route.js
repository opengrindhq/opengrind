function calculateMinimumHP(dungeon) {
    const rows = dungeon.length, cols = dungeon[0].length;
    let best = Infinity;

    // running: sum of the rooms before this one; lowest: the smallest that sum has been
    function walk(i, j, running, lowest) {
        const total = running + dungeon[i][j];
        const low = Math.min(lowest, total);
        const start = Math.max(1, 1 - low);  // enough to have 1 left at the lowest point so far
        if (i === rows - 1 && j === cols - 1) {
            best = Math.min(best, start);
            return;
        }
        let move;
        if (i + 1 < rows) {
            move = "down";
            walk(i + 1, j, total, low);
        }
        if (j + 1 < cols) {
            move = "right";
            walk(i, j + 1, total, low);
        }
    }

    walk(0, 0, 0, Infinity);
    return best;
}
