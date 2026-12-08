/**
 * @param {number[]} a1
 * @param {number[]} a2
 * @return {number}
 */
function longestSpan(a1, a2) {
    const first = new Map([[0, -1]]);
    let total = 0, best = 0;
    for (let k = 0; k < a1.length; k++) {
        total += a1[k] - a2[k];
        if (first.has(total)) {
            best = Math.max(best, k - first.get(total));
        } else {
            first.set(total, k);
        }
    }
    return best;
}
