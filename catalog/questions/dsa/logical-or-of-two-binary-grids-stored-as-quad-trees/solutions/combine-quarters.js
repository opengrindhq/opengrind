/**
 * @param {Node} tree1
 * @param {Node} tree2
 * @return {Node}
 */
function logicalOr(tree1, tree2) {
    if (tree1.isLeaf && tree1.val) return tree1;
    if (tree2.isLeaf && tree2.val) return tree2;
    if (tree1.isLeaf && tree2.isLeaf) return tree1;
    const pa = quarters(tree1);
    const pb = quarters(tree2);
    const out = pa.map((x, i) => logicalOr(x, pb[i]));
    const [tl, tr, bl, br] = out;
    if (tl.isLeaf && tr.isLeaf && bl.isLeaf && br.isLeaf && tl.val === tr.val && tr.val === bl.val && bl.val === br.val) {
        return new Node(tl.val, true);
    }
    return new Node(false, false, tl, tr, bl, br);
}

function quarters(node) {
    // A leaf of 0 stands for four leaves of 0.
    if (node.isLeaf) return [new Node(false, true), new Node(false, true), new Node(false, true), new Node(false, true)];
    return [node.topLeft, node.topRight, node.bottomLeft, node.bottomRight];
}
