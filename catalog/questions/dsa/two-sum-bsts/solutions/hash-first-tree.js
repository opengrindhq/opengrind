/**
 * @param {TreeNode} root1
 * @param {TreeNode} root2
 * @param {number} target
 * @return {boolean}
 */
function twoSumBsts(root1, root2, target) {
    // Remember every value of the first tree, then look up each partner from the second tree.
    const first = new Set();
    let stack = [root1];
    while (stack.length > 0) {
        const node = stack.pop();
        if (!node) continue;
        first.add(node.val);
        stack.push(node.left, node.right);
    }
    stack = [root2];
    while (stack.length > 0) {
        const node = stack.pop();
        if (!node) continue;
        if (first.has(target - node.val)) return true;
        stack.push(node.left, node.right);
    }
    return false;
}
