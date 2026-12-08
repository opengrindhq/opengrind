function averageOfSubtree(root) {
    let count = 0;

    // Returns [sum, size] of the subtree at node.
    function visit(node) {
        if (node === null) return [0, 0];
        const [ls, lc] = visit(node.left);
        const [rs, rc] = visit(node.right);
        const sum = ls + rs + node.val;
        const size = lc + rc + 1;
        if (node.val === Math.floor(sum / size)) count++;
        return [sum, size];
    }

    visit(root);
    return count;
}
