/**
 * @param {number[]} parent
 * @return {number}
 */
function largestTreeRoot(parent) {
    const n = parent.length;
    const root = new Array(n).fill(-1);
    for (let start = 0; start < n; start++) {
        let x = start;
        while (root[x] === -1 && parent[x] !== -1) x = parent[x];
        if (root[x] === -1) root[x] = x;
        const r = root[x];
        let y = start;
        while (root[y] === -1) {
            root[y] = r;
            y = parent[y];
        }
    }
    const treeSize = new Array(n).fill(0);
    for (let x = 0; x < n; x++) treeSize[root[x]]++;
    let best = -1;
    for (let x = 0; x < n; x++) {
        if (parent[x] === -1 && (best === -1 || treeSize[x] > treeSize[best])) best = x;
    }
    return best;
}
