/**
 * @param {TreeNode} root
 * @param {number} k
 * @return {number}
 */
function findClosestLeaf(root, k) {
    // Build the neighbour lists once: each node's children and its parent.
    const near = new Map([[root, []]]);
    const nodes = [];
    let target = null;
    const stack = [root];
    while (stack.length > 0) {
        const current = stack.pop();
        nodes.push(current);
        if (current.val === k) target = current;
        for (const child of [current.left, current.right]) {
            if (child) {
                near.get(current).push(child);
                near.set(child, [current]);
                stack.push(child);
            }
        }
    }
    let bestD = -1;
    let bestVal = -1;
    for (const leaf of nodes) {
        if (leaf.left || leaf.right) continue;
        // Walk from this leaf and count the edges to the target.
        const dist = new Map([[leaf, 0]]);
        const queue = [leaf];
        for (const node of queue) {
            const edges = dist.get(node); // from this leaf to node
            if (node === target) break;
            for (const nb of near.get(node)) {
                if (!dist.has(nb)) {
                    dist.set(nb, edges + 1);
                    queue.push(nb);
                }
            }
        }
        const d = dist.get(target);
        if (bestD === -1 || d < bestD || (d === bestD && leaf.val < bestVal)) {
            bestD = d;
            bestVal = leaf.val;
        }
    }
    return bestVal;
}
