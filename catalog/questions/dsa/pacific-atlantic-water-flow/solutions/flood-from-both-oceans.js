function pacificAtlantic(heights) {
    const rows = heights.length;
    const cols = heights[0].length;

    // Water flows downhill, so climbing uphill from the ocean finds every cell that drains into it.
    const climb = (starts) => {
        const reached = Array.from({length: rows}, () => new Array(cols).fill(false));
        const stack = [];
        for (const [r, c] of starts) {
            reached[r][c] = true;
            stack.push([r, c]);
        }
        const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
        while (stack.length > 0) {
            const [x, y] = stack.pop();
            // A side neighbour not reached yet and at least as high drains into this cell, so it joins the flood.
            const joined = [];
            for (const [dx, dy] of steps) {
                const nx = x + dx, ny = y + dy;
                if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !reached[nx][ny]
                        && heights[nx][ny] >= heights[x][y]) {
                    joined.push([nx, ny]);
                }
            }
            for (const [jx, jy] of joined) {
                reached[jx][jy] = true;
                stack.push([jx, jy]);
            }
        }
        return reached;
    };

    const pacific = [];
    for (let c = 0; c < cols; c++) pacific.push([0, c]);
    for (let r = 1; r < rows; r++) pacific.push([r, 0]);
    const fromPacific = climb(pacific);
    const atlantic = [];
    for (let c = 0; c < cols; c++) atlantic.push([rows - 1, c]);
    for (let r = 0; r < rows - 1; r++) atlantic.push([r, cols - 1]);
    const fromAtlantic = climb(atlantic);
    const result = [];
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (fromPacific[r][c] && fromAtlantic[r][c]) result.push([r, c]);
        }
    }
    return result;
}
