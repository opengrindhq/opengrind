/**
 * @param {TreeNode} root
 * @param {TreeNode} subRoot
 * @return {boolean}
 */
function isSubtree(root, subRoot) {
    function same(start, sub) {
        const waiting = [[start, sub]];
        while (waiting.length > 0) {
            const [x, y] = waiting.pop();
            if (x === null || y === null) {
                if (x !== y) {
                    return false;
                }
                continue;
            }
            if (x.val !== y.val) {
                return false;
            }
            waiting.push([x.left, y.left]);
            waiting.push([x.right, y.right]);
        }
        return true;
    }

    const nodes = root === null ? [] : [root];
    while (nodes.length > 0) {
        const start = nodes.pop();
        if (same(start, subRoot)) {
            return true;
        }
        for (const child of [start.left, start.right]) {
            if (child !== null) {
                nodes.push(child);
            }
        }
    }
    return false;
}
