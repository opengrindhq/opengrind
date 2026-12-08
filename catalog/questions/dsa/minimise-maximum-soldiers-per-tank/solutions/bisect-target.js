/**
 * @param {number[]} soldiers
 * @param {number} tanks
 * @return {number}
 */
function minMaxRatio(soldiers, tanks) {
    let lo = 0, hi = Math.max(...soldiers);
    for (let iter = 0; iter < 100; iter++) {
        const mid = (lo + hi) / 2;
        let need = 0;
        for (const s of soldiers) need += Math.ceil(s / mid);
        if (need <= tanks) hi = mid; else lo = mid;
    }
    return hi;
}
