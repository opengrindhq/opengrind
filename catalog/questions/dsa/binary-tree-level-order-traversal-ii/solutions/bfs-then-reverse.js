/**
 * @param {TreeNode} root
 * @return {number[][]}
 */
function levelOrderBottom(root) {
    let level = root ? [root] : [];
    const groups = [];
    while (level.length > 0) {
        const values = [];
        const nextLevel = [];
        // Parents are read left to right, each adding its left child before its right one,
        // so the next depth comes out left to right too.
        for (const node of level) {
            values.push(node.val);
            if (node.left) {
                nextLevel.push(node.left);
            }
            if (node.right) {
                nextLevel.push(node.right);
            }
        }
        groups.push(values);
        level = nextLevel;
    }
    // The groups were saved from the root down. The answer wants the deepest first.
    return groups.reverse();
}
