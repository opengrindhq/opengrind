/**
 * @param {string} colors
 * @param {number[]} neededTime
 * @return {number}
 */
function minCost(colors, neededTime) {
    const n = colors.length;
    let best = -1; // -1 until a set fits
    // Each bit of mask says whether that balloon is taken off.
    for (let mask = 0; mask < 2 ** n; mask++) {
        const taken = [];
        const kept = [];
        let cost = 0;
        for (let i = 0; i < n; i++) {
            if ((mask >> i) & 1) {
                taken.push(i);
                cost += neededTime[i];
            } else {
                kept.push(colors[i]);
            }
        }
        let fits = true;
        for (let k = 0; k + 1 < kept.length; k++) {
            if (kept[k] === kept[k + 1]) fits = false;
        }
        if (fits && (best === -1 || cost < best)) best = cost;
    }
    return best;
}
