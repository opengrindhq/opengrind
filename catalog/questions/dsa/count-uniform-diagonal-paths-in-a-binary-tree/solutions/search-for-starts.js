function countUniformDiagonals(root) {
    const nodes = root ? [root] : [];
    for (const node of nodes) {
        if (node.left) nodes.push(node.left);
        if (node.right) nodes.push(node.right);
    }
    let count = 0;
    for (let i = 0; i < nodes.length; i++) {
        const start = nodes[i];
        // Look through the list for a node whose right child is this one.
        let parent = null;
        for (let j = 0; j < nodes.length && parent === null; j++) {
            if (nodes[j].right === start) parent = nodes[j];
        }
        if (parent !== null) continue;
        let uniform = true;
        let length = 0;
        for (let node = start; node; node = node.right) {
            length++;
            if (node.val !== start.val) uniform = false;
        }
        if (uniform && length >= 2) count++;
    }
    return count;
}
