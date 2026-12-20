/**
 * @param {TreeNode} p
 * @param {TreeNode} q
 * @return {boolean}
 */
function isSameTree(p, q) {
    // Each entry is a pair of places: a node of p and the node in the same place in q.
    // A pair is taken from the front by moving head on, so no shift is needed.
    const queue = [[p, q]];
    let head = 0;
    while (head < queue.length) {
        const [a, b] = queue[head];
        head += 1;
        if (!a && !b) {
            continue;
        }
        if (!a || !b || a.val !== b.val) {
            return false;
        }
        queue.push([a.left, b.left]);
        queue.push([a.right, b.right]);
    }
    return true;
}
