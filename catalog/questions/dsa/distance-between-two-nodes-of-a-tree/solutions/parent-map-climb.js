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
        const node = pending[i];
        if (node.val === a) nodeA = node;
        if (node.val === b) nodeB = node;
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                pending.push(child);
            }
        }
    }
    // Climb from a to the root. Mark every node with its number of steps from a.
    const stepsFromA = new Map();
    let stepsA = 0;
    for (let climbA = nodeA; climbA; climbA = parent.get(climbA)) {
        stepsFromA.set(climbA, stepsA++);
    }
    // Climb from b to the first marked node: the meeting point.
    let climbB = nodeB;
    let stepsB = 0;
    while (!stepsFromA.has(climbB)) {
        stepsB++;
        climbB = parent.get(climbB);
    }
    return stepsFromA.get(climbB) + stepsB;
}
