/**
 * @param {number[]} arr
 * @return {number}
 */
function minOperations(arr) {
    let best = arr.length;
    for (const target of new Set(arr)) {
        // One operation for each element that is not the target yet.
        let cost = 0;
        for (const x of arr) {
            if (x !== target) cost++;
        }
        best = Math.min(best, cost);
    }
    return best;
}
