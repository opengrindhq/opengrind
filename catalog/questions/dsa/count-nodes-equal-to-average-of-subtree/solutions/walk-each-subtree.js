function averageOfSubtree(root) {
    let count = 0;

    // Adds up the whole subtree, from nothing.
    function totals(node) {
        if (node === null) return [0, 0];
        const [leftSum, leftSize] = totals(node.left);
        const [rightSum, rightSize] = totals(node.right);
        return [leftSum + rightSum + node.val, leftSize + rightSize + 1];
    }

    function visit(node) {
        if (node === null) return;
        const [total, size] = totals(node);
        const average = Math.floor(total / size);
        const matches = node.val === average;
        if (matches) count++;
        visit(node.left);
        visit(node.right);
    }

    visit(root);
    return count;
}
