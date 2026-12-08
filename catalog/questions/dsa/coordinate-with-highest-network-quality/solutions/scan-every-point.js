/**
 * @param {number[][]} towers
 * @param {number} radius
 * @return {number[]}
 */
function bestCoordinate(towers, radius) {
    // A point outside the 0 to 50 box can be moved toward it and never lose a tower or any signal.
    let bestQuality = -1;
    let best = [0, 0];
    for (let x = 0; x <= 50; x++) {
        for (let y = 0; y <= 50; y++) {
            let quality = 0;
            for (const [tx, ty, q] of towers) {
                const d2 = (x - tx) ** 2 + (y - ty) ** 2;
                if (d2 <= radius * radius) {
                    quality += Math.floor(q / (1 + Math.sqrt(d2)));
                }
            }
            if (quality > bestQuality) {
                bestQuality = quality;
                best = [x, y];
            }
        }
    }
    return best;
}
