/**
 * @param {string[]} prices
 * @param {number} target
 * @return {string}
 */
function minRoundingError(prices, target) {
    let floorSum = 0;
    const fracs = [];
    for (const p of prices) {
        const dot = p.indexOf('.');
        const units = Number(p.slice(0, dot)) * 1000 + Number(p.slice(dot + 1));
        floorSum += Math.floor(units / 1000);
        if (units % 1000 !== 0) fracs.push(units % 1000);
    }
    const k = target - floorSum;
    if (k < 0 || k > fracs.length) return "-1";
    fracs.sort((a, b) => b - a);
    let total = fracs.reduce((s, f) => s + f, 0);
    for (let i = 0; i < k; i++) total += 1000 - 2 * fracs[i];
    return `${Math.floor(total / 1000)}.${String(total % 1000).padStart(3, '0')}`;
}
