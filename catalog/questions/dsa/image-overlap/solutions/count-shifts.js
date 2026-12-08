/**
 * @param {number[][]} img1
 * @param {number[][]} img2
 * @return {number}
 */
function largestOverlap(img1, img2) {
    const black1 = [], black2 = [];
    img1.forEach((row, r) => row.forEach((v, c) => { if (v === 1) black1.push([r, c]); }));
    img2.forEach((row, r) => row.forEach((v, c) => { if (v === 1) black2.push([r, c]); }));
    // A slide that lines up one black cell from each picture is the difference between their positions.
    const slides = new Map();
    let best = 0;
    for (const [r1, c1] of black1) {
        for (const [r2, c2] of black2) {
            const key = (r2 - r1 + 64) * 128 + (c2 - c1 + 64);
            const count = (slides.get(key) || 0) + 1;
            slides.set(key, count);
            best = Math.max(best, count);
        }
    }
    return best;
}
