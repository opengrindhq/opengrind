/**
 * @param {number[]} arr
 * @return {number}
 */
function maxCircularSum(arr) {
    const order = [...arr].sort((a, b) => a - b);
    const n = order.length;
    const gaps = new Array(n).fill(0);
    let best = 0;
    do {
        let total = 0;
        for (let i = 0; i < n; i++) {
            gaps[i] = Math.abs(order[i] - order[(i + 1) % n]);
            total += gaps[i];
        }
        best = Math.max(best, total);
    } while (nextOrder(order));
    return best;
}

// Changes order to the next one in dictionary order. False when there is none.
// A circle has no start, so the first value stays where it is.
function nextOrder(order) {
    let a = order.length - 2;
    while (a >= 1 && order[a] >= order[a + 1]) a--;
    if (a < 1) return false;
    let b = order.length - 1;
    while (order[b] <= order[a]) b--;
    [order[a], order[b]] = [order[b], order[a]];
    for (let lo = a + 1, hi = order.length - 1; lo < hi; lo++, hi--) {
        [order[lo], order[hi]] = [order[hi], order[lo]];
    }
    return true;
}
