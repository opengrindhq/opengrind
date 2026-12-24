function minCost(grid) {
    const m = grid.length;
    const n = grid[0].length;
    let dist = Array.from({ length: m }, () => Array(n).fill(Infinity));
    dist[0][0] = 0;

    const dr = [0, 0, 1, -1];
    const dc = [1, -1, 0, 0];

    for (let roundNo = 1; roundNo <= m * n; roundNo++) {
        const newDist = dist.map((row) => [...row]);
        let changed = false;
        for (let r = 0; r < m; r++) {
            for (let c = 0; c < n; c++) {
                if (dist[r][c] === Infinity) continue;
                const curDir = grid[r][c];
                for (let d = 0; d < 4; d++) {
                    const nr = r + dr[d];
                    const nc = c + dc[d];
                    if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                        const weight = curDir === d + 1 ? 0 : 1;
                        if (dist[r][c] + weight < newDist[nr][nc]) {
                            newDist[nr][nc] = dist[r][c] + weight;
                            changed = true;
                        }
                    }
                }
            }
        }
        dist = newDist;
        if (!changed) break;
    }
    return dist[m - 1][n - 1];
}
