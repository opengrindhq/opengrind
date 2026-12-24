function minCost(grid) {
    const m = grid.length;
    const n = grid[0].length;
    const dist = Array.from({ length: m }, () => Array(n).fill(Infinity));
    dist[0][0] = 0;

    // One line of waiting cells, held as two arrays. The front of the line is the end of `front`;
    // once `front` is empty, it is the item of `back` at `backStart`. Each item is [cost, row, column].
    const front = [[0, 0, 0]];
    const back = [];
    let backStart = 0;

    const dr = [0, 0, 1, -1];
    const dc = [1, -1, 0, 0];

    while (front.length > 0 || backStart < back.length) {
        const [cost, r, c] = front.length > 0 ? front.pop() : back[backStart++];
        if (r === m - 1 && c === n - 1) {
            return cost;
        }

        for (let d = 0; d < 4; d++) {
            const nr = r + dr[d];
            const nc = c + dc[d];
            if (nr >= 0 && nr < m && nc >= 0 && nc < n) {
                const weight = grid[r][c] === d + 1 ? 0 : 1;
                const newCost = cost + weight;
                if (newCost < dist[nr][nc]) {
                    dist[nr][nc] = newCost;
                    if (weight === 0) {
                        front.push([newCost, nr, nc]);
                    } else {
                        back.push([newCost, nr, nc]);
                    }
                }
            }
        }
    }
    return dist[m - 1][n - 1];
}
