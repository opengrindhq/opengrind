/**
 * @param {number} n
 * @return {boolean}
 */
function checkPowersOfThree(n) {
    // Only powers no larger than n can be part of the sum.
    const powers = [];
    let p = 1;
    while (p <= n) {
        powers.push(p);
        p *= 3;
    }
    const chosen = [];
    // Adds r more powers to chosen, from position start on, in every possible way.
    function trySets(r, start) {
        if (r === 0) {
            let total = 0;
            for (const power of chosen) total += power;
            return total === n;
        }
        for (let i = start; i + r <= powers.length; i++) {
            chosen.push(powers[i]);
            if (trySets(r - 1, i + 1)) return true;
            chosen.pop();
        }
        return false;
    }
    // Try every set of them, smallest sets first.
    for (let r = 0; r <= powers.length; r++) {
        if (trySets(r, 0)) return true;
    }
    return false;
}
