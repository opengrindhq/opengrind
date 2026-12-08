/**
 * @param {number} x
 * @param {number} target
 * @return {number}
 */
function leastOpsExpressTarget(x, target) {
    // pos: cheapest cost when the running total ends at or above the digits so far; neg: cheapest when below.
    let pos = 0, neg = 0, k = 0;
    while (target > 0) {
        const cur = target % x;
        target = Math.floor(target / x);
        if (k > 0) {
            const nextPos = Math.min(cur * k + pos, (cur + 1) * k + neg);
            const nextNeg = Math.min((x - cur) * k + pos, (x - cur - 1) * k + neg);
            pos = nextPos;
            neg = nextNeg;
        } else {
            pos = cur * 2;
            neg = (x - cur) * 2;
        }
        k++;
    }
    return Math.min(pos, k + neg) - 1;
}
