/**
 * @param {number[][]} pairs
 * @return {number}
 */
function findLongestChain(pairs) {
    const sorted = [...pairs].sort((x, y) => x[1] - y[1]);
    let chain = 0;
    let lastEnd = -Infinity;
    for (const [left, right] of sorted) {
        if (left > lastEnd) {
            chain++;
            lastEnd = right;
        }
    }
    return chain;
}
