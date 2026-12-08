function findLeaves(root) {
    const groups = [];
    function height(node) {
        if (!node) return -1;
        const h = Math.max(height(node.left), height(node.right)) + 1;
        if (h === groups.length) groups.push([]);
        groups[h].push(node.val);
        return h;
    }
    height(root);
    return groups;
}
