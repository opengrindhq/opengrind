function findLeaves(root) {
    const groups = [];
    function height(node) {
        // A missing child is one below a leaf, so a leaf comes out at 0.
        if (!node) return -1;
        const left = height(node.left);
        const right = height(node.right);
        // h: how many rounds pass before this node is a leaf.
        const h = Math.max(left, right) + 1;
        if (h === groups.length) {
            groups.push([node.val]);
        } else {
            groups[h].push(node.val);
        }
        return h;
    }
    height(root);
    return groups;
}
