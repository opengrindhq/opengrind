/**
 * @param {TreeNode} root
 * @return {number[][]}
 */
function levelOrderBottom(root) {
    const levels = [];
    let frontier = root ? [root] : [];
    while (frontier.length > 0) {
        levels.push(frontier.map((node) => node.val));
        const next = [];
        for (const node of frontier) {
            if (node.left) {
                next.push(node.left);
            }
            if (node.right) {
                next.push(node.right);
            }
        }
        frontier = next;
    }
    return levels.reverse();
}
