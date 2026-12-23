/**
 * @param {TreeNode} root
 * @param {number} start
 * @return {number}
 */
function amountOfTime(root, start) {
    // Link every node to its parent and its children, in both directions.
    const neighbours = new Map();
    const link = (a, b) => {
        if (!neighbours.has(a)) neighbours.set(a, []);
        neighbours.get(a).push(b);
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

    // Spread from the start, in the order nodes fall ill. The latest minute is the answer.
    const dist = new Map([[start, 0]]);
    const queue = [start];
    let best = 0;
    for (let head = 0; head < queue.length; head++) {
        const v = queue[head];
        const minute = dist.get(v);
        const later = minute + 1;  // when the healthy neighbours of v fall ill
        const near = neighbours.get(v) || [];
        for (const w of near) {
            if (!dist.has(w)) {
                dist.set(w, later);
                best = Math.max(best, later);
                queue.push(w);
            }
        }
    }
    return best;
}
