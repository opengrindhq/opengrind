/**
 * @param {number[][]} img1
 * @param {number[][]} img2
 * @return {number}
 */
function largestOverlap(img1, img2) {
    const n = img1.length;
    let best = 0;
    // Try every slide, from one full width up or left to one full width down or right.
    for (let dr = -(n - 1); dr < n; dr++) {
        for (let dc = -(n - 1); dc < n; dc++) {
            let overlap = 0;
            for (let r = 0; r < n; r++) {
                for (let c = 0; c < n; c++) {
                    const r2 = r + dr, c2 = c + dc;
                    if (img1[r][c] === 1 && 0 <= r2 && r2 < n && 0 <= c2 && c2 < n) {
                        // A black cell of img1 lands here, still on the grid.
                        if (img2[r2][c2] === 1) overlap++;
                    }
                }
            }
            best = Math.max(best, overlap);
        }
    }
    return best;
}
