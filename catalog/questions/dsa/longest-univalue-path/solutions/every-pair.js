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
        // row: the edges from a to every node b, or 0 when no equal-value path joins them.
        const row = [];
        for (const b of nodes) {
            let edges = 0;
            if (a !== b && a.val === b.val) {
                // Walk up from a, recording how many steps each ancestor is away.
                const up = new Map();
                let steps = 0;
                for (let x = a; x; x = parent.get(x)) {
                    up.set(x, steps);
                    steps += 1;
                }
                // Walk up from b until it reaches an ancestor of a: the meeting point.
                let top = b;
                let downSteps = 0;
                while (!up.has(top)) {
                    top = parent.get(top);
                    downSteps += 1;
                }
                // Every node on both sides, meeting point included, must hold the same value.
                let ok = top.val === a.val;
                for (const start of [a, b]) {
                    for (let x = start; x !== top; x = parent.get(x)) {
                        if (x.val !== a.val) {
                            ok = false;
                        }
                    }
                }
                if (ok) {
                    edges = up.get(top) + downSteps;
                }
            }
            row.push(edges);
            best = Math.max(best, edges);
        }
    }
    return best;
}
