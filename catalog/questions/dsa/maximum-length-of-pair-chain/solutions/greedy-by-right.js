/**
 * @param {number[][]} pairs
 * @return {number}
 */
function findLongestChain(pairs) {
    const ordered = [...pairs].sort((x, y) => x[1] - y[1]);
    let chain = 0;
    let lastEnd = -Infinity;  // nothing is taken yet, so nothing is in the way
    for (const [left, right] of ordered) {
        // Every taken pair ends by lastEnd, so one comparison is enough.
        if (left > lastEnd) {
            chain++;
            lastEnd = right;
        }
    }
    return chain;
}
