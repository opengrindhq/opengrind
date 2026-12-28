function sumRemoteness(grid) {
    const n = grid.length;
    let total = 0;
    for (const row of grid) {
        for (const v of row) {
            if (v !== -1) total += v;
        }
    }
    const seen = Array.from({length: n}, () => new Array(n).fill(false));
    const steps = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    let answer = 0;
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            if (grid[i][j] === -1 || seen[i][j]) continue;
            seen[i][j] = true;
            const stack = [[i, j]];
            let size = 0, part = 0;
            while (stack.length > 0) {
                const [x, y] = stack.pop();
                size++;
                part += grid[x][y];
                for (const [dx, dy] of steps) {
                    const nx = x + dx, ny = y + dy;
                    if (nx >= 0 && nx < n && ny >= 0 && ny < n && grid[nx][ny] !== -1 && !seen[nx][ny]) {
                        seen[nx][ny] = true;
                        stack.push([nx, ny]);
                    }
                }
            }
            const outside = total - part; // what each cell of this group can't reach
            const adds = size * outside;
            answer += adds;
        }
    }
    return answer;
}
