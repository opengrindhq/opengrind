/**
 * @param {number} power
 * @param {number[]} damage
 * @param {number[]} health
 * @return {number}
 */
function leastDamage(power, damage, health) {
    const n = damage.length;
    const attacks = health.map((h) => Math.floor((h + power - 1) / power));
    const order = Array.from({ length: n }, (_, i) => i);
    order.sort((a, b) => attacks[a] * damage[b] - attacks[b] * damage[a]);
    let elapsed = 0, total = 0;
    for (const i of order) {
        elapsed += attacks[i];
        total += damage[i] * elapsed;
    }
    return total;
}
