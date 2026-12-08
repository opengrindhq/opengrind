/**
 * @param {TreeNode} root
 * @param {number} start
 * @return {number}
 */
function amountOfTime(root, start) {
    // Link every node to its parent and its children, in both directions.
    const adj = new Map();
    const link = (a, b) => {
        if (!adj.has(a)) adj.set(a, []);
        adj.get(a).push(b);
    };
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        for (const child of [node.left, node.right]) {
            if (child) {
                link(node.val, child.val);
                link(child.val, node.val);
                stack.push(child);
            }
        }
    }

    // Spread from the start one ring at a time. The last ring reached is the answer.
    const dist = new Map([[start, 0]]);
    const queue = [start];
    let best = 0;
    for (let head = 0; head < queue.length; head++) {
        const v = queue[head];
        for (const w of adj.get(v) || []) {
            if (!dist.has(w)) {
                dist.set(w, dist.get(v) + 1);
                best = Math.max(best, dist.get(w));
                queue.push(w);
            }
        }
    }
    return best;
}
