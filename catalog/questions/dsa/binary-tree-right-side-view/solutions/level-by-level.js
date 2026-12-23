/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function rightSideView(root) {
    const result = [];
    let level = root ? [root] : [];
    while (level.length > 0) {
        // level reads left to right, so its last node is the one furthest right.
        result.push(level[level.length - 1].val);
        const nextLevel = [];
        for (const node of level) {
            if (node.left) nextLevel.push(node.left);
            if (node.right) nextLevel.push(node.right);
        }
        level = nextLevel;
    }
    return result;
}
