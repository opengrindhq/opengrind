/**
 * @param {TreeNode} root
 * @param {number} targetSum
 * @return {boolean}
 */
function hasPathSum(root, targetSum) {
    if (!root) {
        return false;
    }
    // One walk notes each node's parent and collects the leaves.
    const parent = new Map([[root, null]]);
    const leaves = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (!node.left && !node.right) {
            leaves.push(node);
        }
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                stack.push(child);
            }
        }
    }
    for (const leaf of leaves) {
        let total = 0;
        let current = leaf;
        while (current !== null) {
            const value = current.val;
            total += value;
            current = parent.get(current);
        }
        if (total === targetSum) {
            return true;
        }
    }
    return false;
}
