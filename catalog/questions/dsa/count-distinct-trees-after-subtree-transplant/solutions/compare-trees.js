/**
 * @param {number[]} firstParent
 * @param {number[]} secondParent
 * @return {number}
 */
function countDistinctTransplants(firstParent, secondParent) {
    const childrenOf = (parent) => {
        const kids = parent.map(() => []);
        parent.forEach((p, i) => {
            if (p !== -1) kids[p].push(i);
        });
        return kids;
    };
    const kids1 = childrenOf(firstParent);
    const kids2 = childrenOf(secondParent);
    // A tree is the list of its children's trees, so a leaf is an empty list.
    const branch = (u) => kids2[u].map((c) => branch(c));
    const build = (v, leaf, graft) => {
        // A leaf has no children of its own, so the hung branch is its only child.
        if (v === leaf) return [graft];
        return kids1[v].map((c) => build(c, leaf, graft));
    };
    const sameShape = (a, b) => {
        if (a.length === 0 || a.length !== b.length) return a.length === b.length;
        const free = b.slice(); // children of b that have no partner yet
        for (const child of a) {
            const partner = free.findIndex((other) => sameShape(child, other));
            if (partner === -1) return false;
            free.splice(partner, 1);
        }
        return true;
    };
    const root1 = firstParent.indexOf(-1);
    const trees = [];
    for (let leaf = 0; leaf < firstParent.length; leaf++) {
        if (kids1[leaf].length > 0) continue;
        for (let u = 0; u < secondParent.length; u++) {
            trees.push(build(root1, leaf, branch(u)));
        }
    }

    const kept = [];
    for (const tree of trees) {
        let match = kept.findIndex((other) => sameShape(tree, other));
        if (match === -1) { // a new shape
            match = kept.length;
            kept.push(tree);
        }
    }
    return kept.length;
}
