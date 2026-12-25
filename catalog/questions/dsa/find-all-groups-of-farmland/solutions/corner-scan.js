function findFarmland(land) {
    const m = land.length, n = land[0].length;
    const groups = [];
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            let above = false, left = false;
            if (land[r][c] !== 1) continue;
            if (r > 0) above = land[r - 1][c] === 1;
            if (c > 0) left = land[r][c - 1] === 1;
            if (above || left) continue;
            let r2 = r, c2 = c;
            while (r2 + 1 < m && land[r2 + 1][c] === 1) r2++;
            while (c2 + 1 < n && land[r][c2 + 1] === 1) c2++;
            groups.push([r, c, r2, c2]);
        }
    }
    return groups;
}
