/**
 * @param {TreeNode} root
 * @param {number} x
 * @return {number}
 */
function countTriplets(root, x) {
    if (!root) {
        return 0;
    }
    let count = 0;
    // Each entry holds a node, its depth, and the values of its grandparent and parent. A 0 stands for a missing one.
    const stack = [[root, 0, 0, 0]];
    while (stack.length > 0) {
        const [node, depth, grand, parent] = stack.pop();
        const total = grand + parent + node.val;
        // A node at depth 0 or 1 has no grandparent, so no triplet ends there.
        if (depth >= 2 && total > x) {
            count++;
        }
        if (node.left) {
            stack.push([node.left, depth + 1, parent, node.val]);
        }
        if (node.right) {
            stack.push([node.right, depth + 1, parent, node.val]);
        }
    }
    return count;
}
