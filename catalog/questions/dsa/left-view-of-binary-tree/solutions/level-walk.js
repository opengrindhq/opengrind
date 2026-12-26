/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function leftSideView(root) {
    const result = [];
    let level = root ? [root] : [];
    while (level.length > 0) {
        // level reads left to right, so its first node is the one furthest left.
        result.push(level[0].val);
        const nextLevel = [];
        for (const node of level) {
            if (node.left) nextLevel.push(node.left);
            if (node.right) nextLevel.push(node.right);
        }
        level = nextLevel;
    }
    return result;
}
