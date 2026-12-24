function regionsBySlashes(grid) {
    const n = grid.length;
    const m = 3 * n;
    // Each cell becomes a 3 by 3 block of small squares. A line fills one diagonal of its block with wall.
    const fine = Array.from({ length: m }, () => new Array(m).fill(" "));
    for (let i = 0; i < n; i++) {
        for (let j = 0; j < n; j++) {
            const c = grid[i][j];
            if (c === " ") continue;
            for (let k = 0; k < 3; k++) {
                fine[3 * i + k][3 * j + (c === "/" ? 2 - k : k)] = c;
            }
        }
    }

    const seen = Array.from({ length: m }, () => new Array(m).fill(false));

    const flood = (si, sj) => {
        seen[si][sj] = true;
        const filled = [[si, sj]];
        // The list grows while the loop walks it, so every square that joins has its own four sides looked at.
        for (const [x, y] of filled) {
            for (const [nx, ny] of [[x + 1, y], [x - 1, y], [x, y + 1], [x, y - 1]]) {
                if (nx >= 0 && nx < m && ny >= 0 && ny < m && fine[nx][ny] === " " && !seen[nx][ny]) {
                    seen[nx][ny] = true;
                    filled.push([nx, ny]);
                }
            }
        }
        return filled;
    };

    let regions = 0;
    for (let si = 0; si < m; si++) {
        for (let sj = 0; sj < m; sj++) {
            if (!seen[si][sj] && fine[si][sj] === " ") {
                regions++;
                flood(si, sj);
            }
        }
    }
    return regions;
}
