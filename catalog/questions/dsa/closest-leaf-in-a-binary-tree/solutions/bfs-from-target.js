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
        const current = stack.pop();
        if (current.val === k) target = current;
        for (const child of [current.left, current.right]) {
            if (child) {
                parent.set(child, current);
                stack.push(child);
            }
        }
    }
    const seen = new Set([target]);
    let ring = [target];
    let edges = 0; // from the target to every node on this ring
    while (true) {
        let best = -1;
        for (const node of ring) {
            if (!node.left && !node.right && (best === -1 || node.val < best)) best = node.val;
        }
        if (best !== -1) return best;
        const outer = [];
        for (const node of ring) {
            for (const near of [node.left, node.right, parent.get(node)]) {
                if (near && !seen.has(near)) {
                    seen.add(near);
                    outer.push(near);
                }
            }
        }
        ring = outer;
        edges++;
    }
}
