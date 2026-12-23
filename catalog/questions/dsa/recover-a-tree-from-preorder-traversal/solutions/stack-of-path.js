/**
 * @param {string} traversal
 * @return {TreeNode}
 */
function recoverFromPreorder(traversal) {
    let root = null;
    // path[d] is the latest node written at depth d.
    const path = [];
    let i = 0;
    while (i < traversal.length) {
        let depth = 0;
        while (traversal[i] === '-') {
            depth++;
            i++;
        }
        let value = 0;
        while (i < traversal.length && traversal[i] >= '0' && traversal[i] <= '9') {
            value = value * 10 + (traversal.charCodeAt(i) - 48);
            i++;
        }
        const node = new TreeNode(value);
        // Cut the path back to this node's depth: its parent is then last.
        while (path.length > depth) {
            path.pop();
        }
        if (path.length === 0) {
            root = node;
        } else {
            const parent = path[path.length - 1];
            if (parent.left == null) {
                parent.left = node;
            } else {
                parent.right = node;
            }
        }
        path.push(node);
    }
    return root;
}
