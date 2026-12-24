/**
 * @param {number[]} arr
 * @return {number}
 */
function maxTurbulenceSize(arr) {
    const n = arr.length;
    let best = 1;
    for (let start = 0; start < n; start++) {
        let length = 1;
        for (let k = start; k < n - 1; k++) {
            const before = arr[k], now = arr[k + 1];
            if (before === now) break;
            const rising = before < now;
            // Two steps in the same direction in a row end the run.
            if (k > start && rising === (arr[k - 1] < before)) break;
            length++;
        }
        best = Math.max(best, length);
    }
    return best;
}
