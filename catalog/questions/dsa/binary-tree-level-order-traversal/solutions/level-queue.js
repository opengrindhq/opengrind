/**
 * @param {TreeNode} root
 * @return {number[][]}
 */
function levelOrder(root) {
    const result = [];
    let level = root ? [root] : [];
    while (level.length > 0) {
        const values = [];
        const nextLevel = [];
        for (const node of level) {
            values.push(node.val);
            if (node.left) {
                nextLevel.push(node.left);
            }
            if (node.right) {
                nextLevel.push(node.right);
            }
        }
        result.push(values);
        level = nextLevel;
    }
    return result;
}
