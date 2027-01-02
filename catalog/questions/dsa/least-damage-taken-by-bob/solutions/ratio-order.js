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
    // Smaller attacks / damage first, compared by cross-multiplying, so nothing is rounded.
    order.sort((a, b) => attacks[a] * damage[b] - attacks[b] * damage[a]);
    let elapsed = 0, total = 0;
    for (const i of order) {
        elapsed += attacks[i];  // the second enemy i dies
        const taken = damage[i] * elapsed;  // it hit Bob in every second up to then
        total += taken;
    }
    return total;
}
