/**
 * @param {number} num
 * @return {number[]}
 */
function closestDivisors(num) {
    let best = null;
    let bestGap = 0;
    for (const target of [num + 1, num + 2]) {
        let a = Math.floor(Math.sqrt(target));
        let remainder = target % a;
        while (remainder > 0) {
            a--;
            remainder = target % a;
        }
        const b = target / a;
        const gap = b - a;
        if (best === null || gap < bestGap) {
            best = [a, b];
            bestGap = gap;
        }
    }
    return best;
}
