/**
 * @param {number[]} arr
 * @return {number[]}
 */
function indexParityGaps(arr) {
    const totals = [0, 0];
    const seen = [false, false];
    for (let i = 0; i < arr.length; i++) {
        const p = i % 2;
        if (!seen[p]) {
            totals[p] = arr[i];
            seen[p] = true;
        } else {
            totals[p] = Math.abs(totals[p] - arr[i]);
        }
    }
    return totals;
}
