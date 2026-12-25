/**
 * @param {number[][]} img1
 * @param {number[][]} img2
 * @return {number}
 */
function largestOverlap(img1, img2) {
    const black1 = [], black2 = [];
    img1.forEach((row, r) => row.forEach((v, c) => { if (v === 1) black1.push([r, c]); }));
    img2.forEach((row, r) => row.forEach((v, c) => { if (v === 1) black2.push([r, c]); }));
    const slides = new Map();
    let best = 0;
    for (const [r1, c1] of black1) {
        for (const [r2, c2] of black2) {
            // The one slide that puts the first cell on top of the second.
            const dr = r2 - r1, dc = c2 - c1;
            // One number for the pair (dr, dc). Both lie between -29 and 29, so no two slides share a key.
            const key = (dr + 64) * 128 + (dc + 64);
            const count = (slides.get(key) || 0) + 1;
            slides.set(key, count);
            best = Math.max(best, count);
        }
    }
    return best;
}
