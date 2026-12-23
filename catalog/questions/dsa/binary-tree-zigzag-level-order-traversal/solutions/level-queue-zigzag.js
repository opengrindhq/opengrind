/**
 * @param {TreeNode} root
 * @return {number[][]}
 */
function zigzagLevelOrder(root) {
    const result = [];
    let level = root ? [root] : [];
    let leftToRight = true;
    while (level.length > 0) {
        const values = level.map((node) => node.val);
        if (!leftToRight) {
            values.reverse();
        }
        result.push(values);
        const nextLevel = [];
        for (const node of level) {
            if (node.left) {
                nextLevel.push(node.left);
            }
            if (node.right) {
                nextLevel.push(node.right);
            }
        }
        level = nextLevel;
        leftToRight = !leftToRight;
    }
    return result;
}
