/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {number}
 */
function findClosestLeaf(root, k) {
    // Link each node to its parent, so the search can go up as well as down.
    const parent = new Map();
    let target = null;
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node.val === k) target = node;
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                stack.push(child);
            }
        }
    }
    const seen = new Set([target]);
    let level = [target];
    while (true) {
        let best = -1;
        for (const node of level) {
            if (!node.left && !node.right && (best === -1 || node.val < best)) best = node.val;
        }
        if (best !== -1) return best;
        const next = [];
        for (const node of level) {
            for (const near of [node.left, node.right, parent.get(node)]) {
                if (near && !seen.has(near)) {
                    seen.add(near);
                    next.push(near);
                }
            }
        }
        level = next;
    }
}
