function findFarmland(land) {
    const m = land.length, n = land[0].length;
    const seen = land.map(row => row.map(() => false));
    const groups = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (land[r][c] !== 1 || seen[r][c]) continue;
            seen[r][c] = true;
            const stack = [[r, c]];
            let r1 = r, c1 = c, r2 = r, c2 = c;
            while (stack.length > 0) {
                const [y, x] = stack.pop();
                r1 = Math.min(r1, y); c1 = Math.min(c1, x);
                r2 = Math.max(r2, y); c2 = Math.max(c2, x);
                for (const [ny, nx] of [[y + 1, x], [y - 1, x], [y, x + 1], [y, x - 1]]) {
                    if (ny >= 0 && ny < m && nx >= 0 && nx < n && land[ny][nx] === 1 && !seen[ny][nx]) {
                        seen[ny][nx] = true;
                        stack.push([ny, nx]);
                    }
                }
            }
            groups.push([r1, c1, r2, c2]);
        }
    }
    return groups;
}
