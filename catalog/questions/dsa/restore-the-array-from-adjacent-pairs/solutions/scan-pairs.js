/**
 * @param {number[][]} adjacentPairs
 * @return {number[]}
 */
function restoreArray(adjacentPairs) {
    const n = adjacentPairs.length + 1;
    const values = new Set(adjacentPairs.flat());

    // An end of the row appears in exactly one pair. Count each value by scanning all the pairs.
    let cur = null;
    for (const v of values) {
        let count = 0;
        for (const [a, b] of adjacentPairs) {
            if (a === v || b === v) count++;
        }
        if (count === 1 && (cur === null || v < cur)) cur = v;
    }

    const result = [cur];
    let prev = null;
    while (result.length < n) {
        // Find the next neighbour by scanning all the pairs again.
        let nxt = null;
        for (const [a, b] of adjacentPairs) {
            if (cur === a && b !== prev) {
                nxt = b;
                break;
            }
            if (cur === b && a !== prev) {
                nxt = a;
                break;
            }
        }
        result.push(nxt);
        prev = cur;
        cur = nxt;
    }
    return result;
}
