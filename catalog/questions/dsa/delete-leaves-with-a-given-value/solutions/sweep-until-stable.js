function removeLeafNodes(root, target) {
    // Sweep the whole tree, cutting every target leaf, and repeat until a sweep cuts nothing.
    while (true) {
        const cut = []; // the nodes this sweep cuts
        let looked = 0; // how many nodes this sweep looks at
        const stack = [[null, null, root]];
        while (stack.length > 0) {
            const [parent, side, node] = stack.pop();
            if (!node) continue;
            looked++;
            if (!node.left && !node.right && node.val === target) {
                cut.push(node);
                if (!parent) return null;
                parent[side] = null;
                continue;
            }
            stack.push([node, "left", node.left]);
            stack.push([node, "right", node.right]);
        }
        if (cut.length === 0) return root;
    }
}
