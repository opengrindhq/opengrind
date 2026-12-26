function sumEvenGrandparent(root) {
    let total = 0;
    // Each entry: a node, its parent's value and its grandparent's value.
    // Nothing is above the root, so both start at 1: odd, so it never counts.
    const stack = [[root, 1, 1]];
    while (stack.length > 0) {
        const [node, parent, grand] = stack.pop();
        if (grand % 2 === 0) total += node.val;
        for (const child of [node.left, node.right]) {
            // One level down, this node is the parent and its parent is the grandparent.
            if (child !== null) stack.push([child, node.val, parent]);
        }
    }
    return total;
}
