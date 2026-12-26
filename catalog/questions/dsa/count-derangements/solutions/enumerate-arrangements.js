/**
 * @param {number} n
 * @return {number}
 */
function countDerangements(n) {
    const MOD = 1000000007;
    // Items and places are both numbered from 0 here.
    const p = Array.from({ length: n }, (_, i) => i);
    let total = 0;

    // Fill the places from `place` on in every way, then check the whole arrangement.
    function arrange(place) {
        if (place === n) {
            if (p.every((item, i) => item !== i)) total++;
            return;
        }
        for (let i = place; i < n; i++) {
            [p[place], p[i]] = [p[i], p[place]];
            arrange(place + 1);
            [p[place], p[i]] = [p[i], p[place]];
        }
    }

    arrange(0);
    return total % MOD;
}
