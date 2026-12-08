/**
 * @param {TreeNode} root
 * @return {number}
 */
function findSecondMinimumValue(root) {
    const smallest = root.val;
    let second = -1;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.val !== smallest) {
            if (second === -1 || node.val < second) second = node.val;
            continue;
        }
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    return second;
}
