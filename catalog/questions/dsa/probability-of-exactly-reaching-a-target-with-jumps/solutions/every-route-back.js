/**
 * @param {number} n
 * @param {number} p
 * @param {number} x
 * @return {number}
 */
function bootsHelp(n, p, x) {
    const pr = p / 100.0;
    const qr = (100 - p) / 100.0;
    const limit = x / 100.0;

    // The chance of ever landing on spot.
    function chanceAt(spot) {
        if (spot === 0) return 1.0;
        let byTwo = 0.0;
        let byThree = 0.0;
        if (spot >= 2) {
            const twoBack = chanceAt(spot - 2);
            byTwo = twoBack * pr;
        }
        if (spot >= 3) {
            const threeBack = chanceAt(spot - 3);
            byThree = threeBack * qr;
        }
        const chance = byTwo + byThree;
        return chance;
    }

    const result = chanceAt(n);
    return result > limit ? 1 : 0;
}
