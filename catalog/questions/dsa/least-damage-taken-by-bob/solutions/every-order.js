/**
 * @param {number} power
 * @param {number[]} damage
 * @param {number[]} health
 * @return {number}
 */
function leastDamage(power, damage, health) {
    const n = damage.length;
    const attacks = health.map((h) => Math.floor((h + power - 1) / power));  // rounded up
    const order = Array.from({ length: n }, (_, i) => i);
    let best = -1;
    do {
        const dies = new Array(n).fill(0);  // the second each enemy dies
        let elapsed = 0, total = 0;
        for (const i of order) {
            elapsed += attacks[i];
            dies[i] = elapsed;
            total += damage[i] * dies[i];
        }
        if (best === -1 || total < best) best = total;
    } while (nextOrder(order));
    return best;
}

// Changes order to the next one, as in a dictionary. Returns false after the last.
function nextOrder(order) {
    let left = order.length - 2;
    while (left >= 0 && order[left] > order[left + 1]) left--;
    if (left < 0) return false;
    let right = order.length - 1;
    while (order[right] < order[left]) right--;
    [order[left], order[right]] = [order[right], order[left]];
    for (let a = left + 1, b = order.length - 1; a < b; a++, b--) {
        [order[a], order[b]] = [order[b], order[a]];
    }
    return true;
}
