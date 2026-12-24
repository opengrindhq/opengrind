function minDepth(root) {
    // The fewest nodes on a way down from node to a leaf, node itself included.
    function nearest(node) {
        if (node === null) return 0;
        const left = nearest(node.left);
        const right = nearest(node.right);
        // A missing side has no leaf in it, so its 0 must not be taken.
        let below;
        if (node.left === null) below = right;
        else if (node.right === null) below = left;
        else below = Math.min(left, right);
        const depth = 1 + below;
        return depth;
    }

    return nearest(root);
}
