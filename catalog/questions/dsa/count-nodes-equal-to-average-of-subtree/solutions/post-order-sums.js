function averageOfSubtree(root) {
    let count = 0;

    // Returns the sum and the size of the subtree at node.
    function visit(node) {
        if (node === null) return [0, 0];
        const [leftSum, leftSize] = visit(node.left);
        const [rightSum, rightSize] = visit(node.right);
        const total = leftSum + rightSum + node.val;
        const size = leftSize + rightSize + 1;
        const average = Math.floor(total / size);
        const matches = node.val === average;
        if (matches) count++;
        return [total, size];
    }

    visit(root);
    return count;
}
