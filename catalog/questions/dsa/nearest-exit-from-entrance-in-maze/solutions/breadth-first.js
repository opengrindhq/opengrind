/**
 * @param {string[][]} maze
 * @param {number[]} entrance
 * @return {number}
 */
function nearestExit(maze, entrance) {
    const rows = maze.length, cols = maze[0].length;
    const seen = Array.from({length: rows}, () => new Array(cols).fill(false));
    const dr = [-1, 1, 0, 0];
    const dc = [0, 0, -1, 1];
    // Each queue entry is [row, col, steps].
    const queue = [[entrance[0], entrance[1], 0]];
    let head = 0;
    seen[entrance[0]][entrance[1]] = true;
    while (head < queue.length) {
        const [r, c, steps] = queue[head++];
        // The entrance is at distance 0 and does not count as an exit.
        if (steps > 0 && (r === 0 || r === rows - 1 || c === 0 || c === cols - 1)) {
            return steps;
        }
        for (let k = 0; k < 4; k++) {
            const nr = r + dr[k], nc = c + dc[k];
            if (nr >= 0 && nr < rows && nc >= 0 && nc < cols && !seen[nr][nc] && maze[nr][nc] === '.') {
                seen[nr][nc] = true;
                queue.push([nr, nc, steps + 1]);
            }
        }
    }
    return -1;
}
