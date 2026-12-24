/**
 * @param {number[][]} adjacentPairs
 * @return {number[]}
 */
function restoreArray(adjacentPairs) {
    const neighbours = new Map();
    for (const [a, b] of adjacentPairs) {
        if (!neighbours.has(a)) neighbours.set(a, []);
        if (!neighbours.has(b)) neighbours.set(b, []);
        const nearA = neighbours.get(a);
        const nearB = neighbours.get(b);
        nearA.push(b);
        nearB.push(a);
    }

    // The two ends of the row are the values with only one neighbour. Start from the smaller end.
    let cur = null;
    for (const [v, near] of neighbours) {
        if (near.length === 1 && (cur === null || v < cur)) cur = v;
    }

    const n = adjacentPairs.length + 1;
    const result = [cur];
    let prev = null;
    while (result.length < n) {
        // Step to the neighbour we did not just come from.
        const near = neighbours.get(cur);
        const nxt = near.find((v) => v !== prev);
        result.push(nxt);
        prev = cur;
        cur = nxt;
    }
    return result;
}
