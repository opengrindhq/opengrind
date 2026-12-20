/**
 * @param {TreeNode} root
 * @param {TreeNode} p
 * @param {TreeNode} q
 * @return {TreeNode}
 */
function lowestCommonAncestor(root, p, q) {
    const holds = (top, target) => {
        const waiting = [top];
        while (waiting.length > 0) {
            const cur = waiting.pop();
            if (cur === target) return true;
            if (cur.left !== null) waiting.push(cur.left);
            if (cur.right !== null) waiting.push(cur.right);
        }
        return false;
    };

    const nodes = [];
    const stack = [[root, 0]];
    while (stack.length > 0) {
        const [node, depth] = stack.pop();
        nodes.push([depth, node]);
        if (node.left !== null) stack.push([node.left, depth + 1]);
        if (node.right !== null) stack.push([node.right, depth + 1]);
    }

    let best = null;
    let deepest = -1;
    for (const [depth, node] of nodes) {
        const deeper = depth > deepest;  // only a deeper node can beat the best so far
        const found = deeper && holds(node, p);  // p is in this node's subtree
        const both = found && holds(node, q);  // and so is q
        if (both) {
            best = node;
            deepest = depth;
        }
    }
    return best;
}
