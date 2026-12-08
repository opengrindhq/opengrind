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
        return ids.get(key);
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
        const childIds = kids[v].map((c) => buildWithGraft(c, leaf, graft, kids));
        if (v === leaf) childIds.push(graft);
        return nodeId(childIds);
    };
    const kids1 = childrenOf(firstParent);
    const kids2 = childrenOf(secondParent);
    const root1 = firstParent.indexOf(-1);
    const seen = new Set();
    for (let leaf = 0; leaf < firstParent.length; leaf++) {
        if (kids1[leaf].length > 0) continue;
        for (let u = 0; u < secondParent.length; u++) {
            const graft = subtreeId(u, kids2);
            seen.add(buildWithGraft(root1, leaf, graft, kids1));
        }
    }
    return seen.size;
}
