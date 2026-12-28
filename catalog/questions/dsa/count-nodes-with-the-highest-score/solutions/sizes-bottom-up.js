/**
 * @param {number[]} parents
 * @return {number}
 */
function countHighestScoreNodes(parents) {
    const n = parents.length;
    const children = Array.from({ length: n }, () => []);
    for (let i = 1; i < n; i++) children[parents[i]].push(i);
    // Breadth-first order: every node comes after its parent.
    const order = [0];
    for (let k = 0; k < order.length; k++) order.push(...children[order[k]]);
    // Going backwards, every child is finished before its parent.
    const size = new Array(n).fill(1);
    for (let k = n - 1; k >= 1; k--) {
        const node = order[k];
        const parent = parents[node];
        size[parent] += size[node];
    }
    let best = 0, count = 0;
    for (let removed = 0; removed < n; removed++) {
        let score = 1;
        for (const child of children[removed]) score *= size[child];
        const above = n - size[removed];
        if (above > 0) score *= above; // nothing is above the root
        if (score > best) {
            best = score;
            count = 1;
        } else if (score === best) {
            count++;
        }
    }
    return count;
}
