/**
 * @param {number[]} firstParent
 * @param {number[]} secondParent
 * @return {number}
 */
function countDistinctTransplants(firstParent, secondParent) {
    const ids = new Map();
    const nodeId = (childIds) => {
        const key = childIds.slice().sort((a, b) => a - b).join(',');
        if (!ids.has(key)) ids.set(key, ids.size);
        const number = ids.get(key);
        return number;
    };
    const childrenOf = (parent) => {
        const kids = parent.map(() => []);
        parent.forEach((p, i) => {
            if (p !== -1) kids[p].push(i);
        });
        return kids;
    };
    const subtreeId = (u, kids) => nodeId(kids[u].map((c) => subtreeId(c, kids)));
    const buildWithGraft = (v, leaf, graft, kids) => {
        // A leaf has no children of its own, so the hung branch is its only child.
        if (v === leaf) return nodeId([graft]);
        return nodeId(kids[v].map((c) => buildWithGraft(c, leaf, graft, kids)));
    };
    const kids1 = childrenOf(firstParent);
    const kids2 = childrenOf(secondParent);
    const root1 = firstParent.indexOf(-1);
    const seen = new Set();
    for (let leaf = 0; leaf < firstParent.length; leaf++) {
        if (kids1[leaf].length > 0) continue;
        for (let u = 0; u < secondParent.length; u++) {
            const graft = subtreeId(u, kids2);
            const shape = buildWithGraft(root1, leaf, graft, kids1);
            seen.add(shape);
        }
    }
    return seen.size;
}
