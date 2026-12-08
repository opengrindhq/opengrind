function trapRainWater(heightMap) {
    const rows = heightMap.length, cols = heightMap[0].length;
    let tallest = 0;
    for (const row of heightMap) {
        for (const h of row) tallest = Math.max(tallest, h);
    }

    // Heights are small, so a bucket per level does the job of a heap.
    const buckets = Array.from({ length: tallest + 1 }, () => []);
    const seen = Array.from({ length: rows }, () => new Array(cols).fill(false));
    for (let r = 0; r < rows; r++) {
        for (let c = 0; c < cols; c++) {
            if (r === 0 || r === rows - 1 || c === 0 || c === cols - 1) {
                buckets[heightMap[r][c]].push([r, c]);
                seen[r][c] = true;
            }
        }
    }

    const dr = [1, -1, 0, 0], dc = [0, 0, 1, -1];
    let total = 0;
    for (let level = 0; level <= tallest; level++) {
        while (buckets[level].length > 0) {
            const [r, c] = buckets[level].pop();
            for (let k = 0; k < 4; k++) {
                const nr = r + dr[k], nc = c + dc[k];
                if (nr < 0 || nr >= rows || nc < 0 || nc >= cols || seen[nr][nc]) continue;
                seen[nr][nc] = true;
                const h = heightMap[nr][nc];
                total += Math.max(0, level - h);
                buckets[Math.max(level, h)].push([nr, nc]);
            }
        }
    }
    return total;
}
