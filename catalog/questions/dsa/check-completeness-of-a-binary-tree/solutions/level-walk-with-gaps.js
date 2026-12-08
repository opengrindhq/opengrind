/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isCompleteTree(root) {
    // Missing children go into the queue as null, so the walk sees every gap in order.
    const pending = [root];
    let head = 0;
    let sawGap = false;
    while (head < pending.length) {
        const node = pending[head++];
        if (!node) {
            sawGap = true;
            continue;
        }
        if (sawGap) return false;
        pending.push(node.left, node.right);
    }
    return true;
}
