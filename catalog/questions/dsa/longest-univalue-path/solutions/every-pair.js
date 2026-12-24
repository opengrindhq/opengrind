/**
 * @param {TreeNode} root
 * @return {number}
 */
function longestUnivaluePath(root) {
    if (!root) {
        return 0;
    }
    const parent = new Map([[root, null]]);
    const nodes = [root];
    for (const node of nodes) {
        for (const child of [node.left, node.right]) {
            if (child) {
                parent.set(child, node);
                nodes.push(child);
            }
        }
    }
    let best = 0;
    for (const a of nodes) {
        // Walk up from a, recording how many steps each ancestor is away.
        const up = new Map();
        let x = a;
        for (let steps = 0; x; steps++) {
            up.set(x, steps);
            x = parent.get(x);
        }
        // row: the edges from a to every node b, or 0 when no equal-value path joins them.
        const row = new Array(nodes.length).fill(0);
        for (let j = 0; j < nodes.length; j++) {
            const b = nodes[j];
            if (a === b || a.val !== b.val) {
                continue;
            }
            // Walk up from b until it reaches an ancestor of a: the meeting point.
            let top = b;
            let downSteps = 0;
            while (!up.has(top)) {
                top = parent.get(top);
                downSteps++;
            }
            // Every node on both sides, meeting point included, must hold the same value.
            x = a;
            while (x !== top && x.val === a.val) {
                x = parent.get(x);
            }
            let y = b;
            while (y !== top && y.val === a.val) {
                y = parent.get(y);
            }
            if (x === top && y === top && top.val === a.val) {
                row[j] = up.get(top) + downSteps;
                best = Math.max(best, row[j]);
            }
        }
    }
    return best;
}
