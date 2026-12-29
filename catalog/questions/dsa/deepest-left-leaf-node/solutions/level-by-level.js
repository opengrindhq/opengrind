/**
 * @param {TreeNode} root
 * @return {number}
 */
function deepestLeftLeaf(root) {
    let best = -1;
    let level = [[root, false]];
    while (level.length > 0) {
        let levelBest = -1;
        const nextLevel = [];
        for (const [node, isLeft] of level) {
            if (isLeft && !node.left && !node.right) {
                levelBest = Math.max(levelBest, node.val);
            }
            if (node.left) nextLevel.push([node.left, true]);
            if (node.right) nextLevel.push([node.right, false]);
        }
        if (levelBest !== -1) best = levelBest;
        level = nextLevel;
    }
    return best;
}
