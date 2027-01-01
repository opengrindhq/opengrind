function countSafeSquares(n, knights, rooks, bishops, queens) {
    const blocked = Array.from({ length: n }, () => new Array(n).fill(false));
    for (const group of [knights, rooks, bishops, queens]) {
        for (const [r, c] of group) blocked[r][c] = true;
    }
    const attacked = Array.from({ length: n }, () => new Array(n).fill(false));
    const knightSteps = [[1, 2], [2, 1], [2, -1], [1, -2], [-1, -2], [-2, -1], [-2, 1], [-1, 2]];
    for (const [r, c] of knights) {
        for (const [dr, dc] of knightSteps) {
            const nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < n && nc >= 0 && nc < n) attacked[nr][nc] = true;
        }
    }
    const straight = [[1, 0], [-1, 0], [0, 1], [0, -1]];
    const diagonal = [[1, 1], [1, -1], [-1, 1], [-1, -1]];
    const sliders = [[rooks, straight], [bishops, diagonal], [queens, straight.concat(diagonal)]];
    for (const [group, directions] of sliders) {
        for (const [r, c] of group) {
            for (const [dr, dc] of directions) {
                const line = []; // the squares attacked along this line
                let nr = r + dr, nc = c + dc;
                while (nr >= 0 && nr < n && nc >= 0 && nc < n && !blocked[nr][nc]) {
                    line.push([nr, nc]);
                    attacked[nr][nc] = true;
                    nr += dr;
                    nc += dc;
                }
            }
        }
    }
    let count = 0;
    for (let r = 0; r < n; r++) {
        for (let c = 0; c < n; c++) {
            if (!blocked[r][c] && !attacked[r][c]) count++;
        }
    }
    return count;
}
