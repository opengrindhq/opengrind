/**
 * @param {TreeNode} root1
 * @param {TreeNode} root2
 * @param {number} target
 * @return {boolean}
 */
function twoSumBsts(root1, root2, target) {
    // For each value of the first tree, search the second tree for its partner.
    const pending = [root1];
    while (pending.length > 0) {
        const node = pending.pop();
        const need = target - node.val;
        let cur = root2;
        while (cur && cur.val !== need) cur = need < cur.val ? cur.left : cur.right;
        if (cur) return true;
        if (node.left) pending.push(node.left);
        if (node.right) pending.push(node.right);
    }
    return false;
}
