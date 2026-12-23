/**
 * @param {TreeNode} root
 * @return {number}
 */
function goodNodes(root) {
    if (!root) {
        return 0;
    }
    let count = 0;
    // Each entry pairs a node with the largest value on the path above it. Nothing is above the root.
    const stack = [[root, -Infinity]];
    while (stack.length > 0) {
        const [node, above] = stack.pop();
        if (node.val >= above) {
            count++;
        }
        // The largest value above each child: this node is on its path now too.
        const best = Math.max(above, node.val);
        if (node.left) {
            stack.push([node.left, best]);
        }
        if (node.right) {
            stack.push([node.right, best]);
        }
    }
    return count;
}
