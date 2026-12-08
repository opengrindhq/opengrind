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
    const stack = [[root, 0, 0, 0]];
    while (stack.length > 0) {
        const [node, depth, grand, parent] = stack.pop();
        if (depth >= 2 && grand + parent + node.val > x) {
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
