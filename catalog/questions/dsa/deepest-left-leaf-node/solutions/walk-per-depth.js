/**
 * @param {TreeNode} root
 * @return {number}
 */
function deepestLeftLeaf(root) {
    let best = -1;
    let depth = 0;
    while (true) {
        depth++;
        let levelBest = -1;
        const reached = [];
        const stack = [[root, 1, false]];
        while (stack.length > 0) {
            const [node, d, isLeft] = stack.pop();
            if (d === depth) {
                reached.push(node);
                if (isLeft && !node.left && !node.right) {
                    levelBest = Math.max(levelBest, node.val);
                }
            } else {
                if (node.left) stack.push([node.left, d + 1, true]);
                if (node.right) stack.push([node.right, d + 1, false]);
            }
        }
        // No node is this deep, so the walk before this one was the last useful one.
        if (reached.length === 0) return best;
        if (levelBest !== -1) best = levelBest;
    }
}
