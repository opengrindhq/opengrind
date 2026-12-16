function numIslands(grid) {
    const rows = grid.length, cols = grid[0].length;
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
    const dy = [-1, 1, 0, 0], dx = [0, 0, -1, 1];
    let count = 0;
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (grid[r][c] !== "1" || seen[r][c]) continue;
            count++;
            seen[r][c] = true;
            const stack = [[r, c]];
            while (stack.length > 0) {
                const [y, x] = stack.pop();
                // Land on one of its four sides that nobody marked yet joins the island.
                const joined = [];
                for (let k = 0; k < 4; k++) {
                    const ny = y + dy[k], nx = x + dx[k];
                    if (ny >= 0 && ny < rows && nx >= 0 && nx < cols && grid[ny][nx] === "1" && !seen[ny][nx]) {
                        joined.push([ny, nx]);
                    }
                }
                for (const cell of joined) {
                    seen[cell[0]][cell[1]] = true;
                    stack.push(cell);
                }
            }
        }
    }
    return count;
}
