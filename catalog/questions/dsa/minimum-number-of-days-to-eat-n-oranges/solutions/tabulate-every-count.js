/**
 * @param {number} n
 * @return {number}
 */
function minDays(n) {
    // best[pile] is the fewest days for a pile of that size, filled in from the smallest pile up.
    const best = new Array(n + 1).fill(0);
    for (let pile = 1; pile <= n; pile++) {
        const half = Math.floor(pile / 2);
        const third = Math.floor(pile / 3);
        const extraHalf = pile % 2;   // 0 when the pile can be halved
        const extraThird = pile % 3;  // 0 when two thirds of the pile can be eaten
        let fewest = best[pile - 1] + 1;
        if (extraHalf === 0) fewest = Math.min(fewest, best[half] + 1);
        if (extraThird === 0) fewest = Math.min(fewest, best[third] + 1);
        best[pile] = fewest;
    }
    return best[n];
}
