/**
 * @param {string} current
 * @param {string} correct
 * @return {number}
 */
function convertTime(current, correct) {
    const toMinutes = (clock) => Number(clock.slice(0, 2)) * 60 + Number(clock.slice(3, 5));
    const gap = toMinutes(correct) - toMinutes(current);
    const fewest = new Array(gap + 1).fill(0); // fewest[t]: the fewest operations that cover t minutes
    for (let total = 1; total <= gap; total++) {
        let best = fewest[total - 1] + 1; // a step of 1 always fits
        for (const step of [5, 15, 60]) {
            if (step <= total) {
                best = Math.min(best, fewest[total - step] + 1);
            }
        }
        fewest[total] = best;
    }
    return fewest[gap];
}
