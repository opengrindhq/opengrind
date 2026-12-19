function pacificAtlantic(heights) {
    const rows = heights.length;
    const cols = heights[0].length;
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    const result = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            // Search downhill from this one cell, starting from nothing each time.
            const reached = Array.from({length: rows}, () => new Array(cols).fill(false));
            reached[r][c] = true;
            const stack = [[r, c]];
            while (stack.length > 0) {
                const [x, y] = stack.pop();
                // A side neighbour not reached yet and not higher takes this cell's water.
                const joined = [];
                for (const [dx, dy] of steps) {
                    const nx = x + dx, ny = y + dy;
                    if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !reached[nx][ny]
                            && heights[nx][ny] <= heights[x][y]) {
                        joined.push([nx, ny]);
                    }
                }
                for (const [jx, jy] of joined) {
                    reached[jx][jy] = true;
                    stack.push([jx, jy]);
                }
            }
            let toPacific = false, toAtlantic = false;
            for (let x = 0; x < rows; x++) {
                for (let y = 0; y < cols; y++) {
                    if (!reached[x][y]) continue;
                    if (x === 0 || y === 0) toPacific = true;
                    if (x === rows - 1 || y === cols - 1) toAtlantic = true;
                }
            }
            if (toPacific && toAtlantic) result.push([r, c]);
        }
    }
    return result;
}
