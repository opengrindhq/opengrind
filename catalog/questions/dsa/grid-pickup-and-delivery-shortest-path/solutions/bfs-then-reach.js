function minJourney(grid) {
    const n = grid.length, m = grid[0].length;
    let sr = 0, sc = 0, pr = 0, pc = 0, er = 0, ec = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < m; c++) {
            if (grid[r][c] === 'S') { sr = r; sc = c; }
            else if (grid[r][c] === 'P') { pr = r; pc = c; }
            else if (grid[r][c] === 'D') { er = r; ec = c; }
        }
    }
    // Leg one: fewest steps from S to P in four directions.
    const dist = Array.from({ length: n }, () => new Array(m).fill(-1));
    dist[sr][sc] = 0;
    const queue = [[sr, sc]];
    const dirs = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    for (let head = 0; head < queue.length; head++) {
        const [r, c] = queue[head];
        const steps = dist[r][c] + 1; // what a neighbour reached from here gets
        for (const [dRow, dCol] of dirs) {
            const nr = r + dRow, nc = c + dCol;
            if (nr >= 0 && nr < n && nc >= 0 && nc < m && dist[nr][nc] < 0 && grid[nr][nc] !== '#') {
                dist[nr][nc] = steps;
                queue.push([nr, nc]);
            }
        }
    }
    if (dist[pr][pc] < 0) return -1;
    // Leg two: mark the cells reachable from P going only down or right.
    const reach = Array.from({ length: n }, () => new Array(m).fill(false));
    for (let row = pr; row < n; row++) {
        for (let col = pc; col < m; col++) {
            if (grid[row][col] === '#') continue;
            if (row === pr && col === pc) {
                reach[row][col] = true;
            } else {
                const fromAbove = row > pr && reach[row - 1][col];
                const fromLeft = col > pc && reach[row][col - 1];
                reach[row][col] = fromAbove || fromLeft;
            }
        }
    }
    if (!reach[er][ec]) return -1;
    // Every route down and right from P to D has this same length.
    const first = dist[pr][pc];
    const second = (er - pr) + (ec - pc);
    return first + second;
}
