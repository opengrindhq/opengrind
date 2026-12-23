/**
 * @param {number} n
 * @return {number}
 */
function bulbSwitch(n) {
    let on = 0;
    for (let bulb = 1; bulb <= n; bulb++) {
        // Round d flips this bulb when d divides it. Then round bulb / d, its partner, flips it too.
        let divisors = 0;
        let d = 0;
        while ((d + 1) * (d + 1) <= bulb) {
            d++;
            const rest = bulb % d;
            if (rest === 0) {
                const partner = bulb / d;
                divisors += partner === d ? 1 : 2;
            }
        }
        if (divisors % 2 === 1) {
            on++;
        }
    }
    return on;
}
