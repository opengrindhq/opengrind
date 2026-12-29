/**
 * @param {string[]} prices
 * @param {number} target
 * @return {string}
 */
function minRoundingError(prices, target) {
    // Count in thousandths, so every error is a whole number.
    let floorSum = 0;
    const fracs = [];
    for (const p of prices) {
        const dot = p.indexOf('.');
        const units = Number(p.slice(0, dot)) * 1000 + Number(p.slice(dot + 1));
        const floor = Math.floor(units / 1000);
        const frac = units % 1000;
        floorSum += floor;
        if (frac !== 0) fracs.push(frac);
    }
    // Each price that goes up instead of down adds 1 to the sum, so exactly k must go up.
    const k = target - floorSum;
    if (k < 0 || k > fracs.length) return "-1";
    fracs.sort((a, b) => b - a);
    let total = fracs.reduce((sum, frac) => sum + frac, 0);
    for (let i = 0; i < k; i++) {
        const down = fracs[i];
        const up = 1000 - down;
        // Going up swaps the error of going down for the error of going up.
        total += up - down;
    }
    return `${Math.floor(total / 1000)}.${String(total % 1000).padStart(3, '0')}`;
}
