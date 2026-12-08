/**
 * @param {TreeNode} root
 * @param {TreeNode} subRoot
 * @return {boolean}
 */
function isSubtree(root, subRoot) {
    function sameTree(a, b) {
        const pending = [[a, b]];
        while (pending.length > 0) {
            const [x, y] = pending.pop();
            if (x === null || y === null) {
                if (x !== y) {
                    return false;
                }
                continue;
            }
            if (x.val !== y.val) {
                return false;
            }
            pending.push([x.left, y.left]);
            pending.push([x.right, y.right]);
        }
        return true;
    }

    const nodes = root === null ? [] : [root];
    while (nodes.length > 0) {
        const node = nodes.pop();
        if (sameTree(node, subRoot)) {
            return true;
        }
        if (node.left !== null) {
            nodes.push(node.left);
        }
        if (node.right !== null) {
            nodes.push(node.right);
        }
    }
    return false;
}
