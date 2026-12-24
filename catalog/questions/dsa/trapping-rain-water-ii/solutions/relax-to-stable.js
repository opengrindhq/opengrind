function trapRainWater(heightMap) {
    const rows = heightMap.length, cols = heightMap[0].length;
    const FAR = 1e9;  // above any height
    // Border cells sit at their own height. Interior cells start at FAR, above any possible level.
    const level = heightMap.map((row, r) =>
        row.map((h, c) => (r === 0 || r === rows - 1 || c === 0 || c === cols - 1 ? h : FAR)));

    let changed = true;
    while (changed) {
        changed = false;
        for (let r = 1; r < rows - 1; r++) {
            for (let c = 1; c < cols - 1; c++) {
                const lowestWall = Math.min(level[r - 1][c], level[r + 1][c], level[r][c - 1], level[r][c + 1]);
                const newLevel = Math.max(heightMap[r][c], lowestWall);
                if (newLevel < level[r][c]) {
                    level[r][c] = newLevel;
                    changed = true;
                }
            }
        }
    }

    let total = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) total += level[r][c] - heightMap[r][c];
    }
    return total;
}
