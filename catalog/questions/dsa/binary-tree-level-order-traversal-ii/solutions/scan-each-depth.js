/**
 * @param {TreeNode} root
 * @return {number[][]}
 */
function levelOrderBottom(root) {
    const groups = [];
    if (!root) {
        return groups;
    }
    let depth = 0;
    while (true) {
        // One walk from the root, which keeps only the values at this depth.
        const values = [];
        const stack = [[root, 0]];
        while (stack.length > 0) {
            const [node, here] = stack.pop();
            if (here === depth) {
                values.push(node.val);
            } else {
                // Push right first so the left child is popped first and the group stays left to right.
                if (node.right) {
                    stack.push([node.right, here + 1]);
                }
                if (node.left) {
                    stack.push([node.left, here + 1]);
                }
            }
        }
        if (values.length === 0) {
            break;
        }
        groups.push(values);
        depth++;
    }
    return groups.reverse();
}
