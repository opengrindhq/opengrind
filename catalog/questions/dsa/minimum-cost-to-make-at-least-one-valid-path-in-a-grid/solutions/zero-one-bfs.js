function minCost(grid) {
    const m = grid.length;
    const n = grid[0].length;
    const dist = Array.from({ length: m }, () => Array(n).fill(Infinity));
    dist[0][0] = 0;

    const head = [[0, 0]];
    const tail = [];

    const dr = [0, 0, 1, -1];
    const dc = [1, -1, 0, 0];

    while (head.length > 0 || tail.length > 0) {
        let curr;
        if (head.length > 0) {
            curr = head.pop();
        } else {
            curr = tail.shift();
        }
        const [r, c] = curr;
        if (r === m - 1 && c === n - 1) {
            return dist[r][c];
        }

        const curDir = grid[r][c];
        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d];
            const nc = c + dc[d];
            if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                const weight = (curDir === d + 1) ? 0 : 1;
                const newCost = dist[r][c] + weight;
                if (newCost < dist[nr][nc]) {
                    dist[nr][nc] = newCost;
                    if (weight === 0) {
                        head.push([nr, nc]);
                    } else {
                        tail.push([nr, nc]);
                    }
                }
            }
        }
    }
    return dist[m - 1][n - 1];
}
