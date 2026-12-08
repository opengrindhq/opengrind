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
    for (let k = n - 1; k >= 1; k--) size[parents[order[k]]] += size[order[k]];
    let best = 0, count = 0;
    for (let v = 0; v < n; v++) {
        let score = 1;
        for (const c of children[v]) score *= size[c];
        const up = n - size[v];
        if (up > 0) score *= up;
        if (score > best) {
            best = score;
            count = 1;
        } else if (score === best) {
            count++;
        }
    }
    return count;
}
