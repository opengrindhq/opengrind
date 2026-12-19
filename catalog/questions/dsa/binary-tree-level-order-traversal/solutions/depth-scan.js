/**
 * @param {TreeNode} root
 * @return {number[][]}
 */
function levelOrder(root) {
    const result = [];
    let depth = 0;
    while (true) {
        const values = [];
        const stack = root ? [[root, 0]] : [];
        while (stack.length > 0) {
            const [node, here] = stack.pop();
            if (here === depth) {
                values.push(node.val);
            }
            // The right child goes on first so the left child is popped first: same-depth values come out left to right.
            for (const child of [node.right, node.left]) {
                if (child) {
                    stack.push([child, here + 1]);
                }
            }
        }
        if (values.length === 0) {
            return result;
        }
        result.push(values);
        depth++;
    }
}
