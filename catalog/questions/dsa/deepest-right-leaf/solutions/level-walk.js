function deepestRightLeaf(tree) {
    let best = -1, bestDepth = -1;
    const pending = [[tree, 0, false]];
    for (let head = 0; head < pending.length; head++) {
        const [node, depth, isRight] = pending[head];
        const isLeaf = !node.left && !node.right;
        if (isLeaf && isRight && depth >= bestDepth) {
            best = node.val;
            bestDepth = depth;
        }
        if (node.left) pending.push([node.left, depth + 1, false]);
        if (node.right) pending.push([node.right, depth + 1, true]);
    }
    return best;
}
