/**
 * @param {TreeNode} root1
 * @param {TreeNode} root2
 * @param {number} target
 * @return {boolean}
 */
function twoSumBsts(root1, root2, target) {
    // Remember every value of the first tree, then look up each partner from the second tree.
    const first = new Set();
    let pending = [root1];
    while (pending.length > 0) {
        const node = pending.pop();
        first.add(node.val);
        if (node.left) pending.push(node.left);
        if (node.right) pending.push(node.right);
    }
    pending = [root2];
    while (pending.length > 0) {
        const node = pending.pop();
        const need = target - node.val;
        if (first.has(need)) return true;
        if (node.left) pending.push(node.left);
        if (node.right) pending.push(node.right);
    }
    return false;
}
