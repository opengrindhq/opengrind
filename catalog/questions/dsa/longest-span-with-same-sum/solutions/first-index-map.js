/**
 * @param {number[]} a1
 * @param {number[]} a2
 * @return {number}
 */
function longestSpan(a1, a2) {
    const first = new Map([[0, -1]]);  // each total's first position; 0 comes before the arrays
    let total = 0, best = 0;
    for (let k = 0; k < a1.length; k++) {
        const gain = a1[k] - a2[k];
        total += gain;
        let length = 0;
        if (first.has(total)) {
            const before = first.get(total);
            length = k - before;  // the gains after before, up to k, cancel out
        } else {
            first.set(total, k);  // only the first position, never a later one
        }
        best = Math.max(best, length);
    }
    return best;
}
