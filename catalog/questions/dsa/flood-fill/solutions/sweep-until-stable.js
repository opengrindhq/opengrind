/**
 * @param {number[][]} image
 * @param {number} sr
 * @param {number} sc
 * @param {number} color
 * @return {number[][]}
 */
function floodFill(image, sr, sc, color) {
    const old = image[sr][sc];
    if (old === color) return image;
    const m = image.length, n = image[0].length;
    const inside = Array.from({ length: m }, () => new Array(n).fill(false));
    inside[sr][sc] = true;
    let changed = true;
    while (changed) {
        const joined = [];  // The cells this scan adds to the region.
        for (let r = 0; r < m; r++) {
            for (let c = 0; c < n; c++) {
                if (inside[r][c] || image[r][c] !== old) continue;
                if ((r > 0 && inside[r - 1][c]) || (r + 1 < m && inside[r + 1][c])
                        || (c > 0 && inside[r][c - 1]) || (c + 1 < n && inside[r][c + 1])) {
                    inside[r][c] = true;
                    joined.push([r, c]);
                }
            }
        }
        changed = joined.length > 0;
    }
    for (let r = 0; r < m; r++) {
        for (let c = 0; c < n; c++) {
            if (inside[r][c]) image[r][c] = color;
        }
    }
    return image;
}
