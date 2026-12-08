/**
 * @param {TreeNode} root
 * @param {number} a
 * @param {number} b
 * @return {number}
 */
function distanceBetweenNodes(root, a, b) {
    const parent = new Map([[root, null]]);
    const pending = [root];
    let nodeA = null;
    let nodeB = null;
    for (let i = 0; i < pending.length; i++) {
        const current = pending[i];
        if (current.val === a) nodeA = current;
        if (current.val === b) nodeB = current;
        for (const child of [current.left, current.right]) {
            if (child) {
                parent.set(child, current);
                pending.push(child);
            }
        }
    }
    // Every node on the way up from a, with its number of steps from a.
    const stepsFromA = new Map();
    let steps = 0;
    for (let node = nodeA; node; node = parent.get(node)) {
        stepsFromA.set(node, steps++);
    }
    // Climb from b until the walk meets a node already on a's way up.
    let node = nodeB;
    steps = 0;
    while (!stepsFromA.has(node)) {
        node = parent.get(node);
        steps++;
    }
    return steps + stepsFromA.get(node);
}
