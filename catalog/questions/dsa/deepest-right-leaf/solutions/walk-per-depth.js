function deepestRightLeaf(tree) {
    let best = -1;
    for (let depth = 0; ; depth++) {
        const reached = [];
        const stack = [[tree, 0, false]];
        while (stack.length > 0) {
            const [node, d, isRight] = stack.pop();
            if (d === depth) {
                reached.push(node);
                // Every walk goes one level deeper, left to right, so a right leaf found now beats the one before it.
                if (isRight && !node.left && !node.right) best = node.val;
            } else {
                // The right child goes on first, so the left one comes off first.
                if (node.right) stack.push([node.right, d + 1, true]);
                if (node.left) stack.push([node.left, d + 1, false]);
            }
        }
        // No node is this deep, so every level has been searched.
        if (reached.length === 0) return best;
    }
}
