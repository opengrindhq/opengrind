/**
 * @param {TreeNode} root
 * @return {boolean}
 */
function isValidBst(root) {
    // Every value in the subtree below this node, found without recursion.
    function under(node) {
        const out = [];
        const stack = [node];
        while (stack.length > 0) {
            const cur = stack.pop();
            out.push(cur.val);
            if (cur.left !== null) stack.push(cur.left);
            if (cur.right !== null) stack.push(cur.right);
        }
        return out;
    }

    const nodes = [root];
    while (nodes.length > 0) {
        const node = nodes.pop();
        if (node === null) continue;
        // A loop, not Math.max(...values): spreading 10,000 values into one call can overflow the call stack.
        if (node.left !== null) {
            let biggest = -Infinity;
            for (const value of under(node.left)) biggest = Math.max(biggest, value);
            if (biggest >= node.val) return false;
        }
        if (node.right !== null) {
            let smallest = Infinity;
            for (const value of under(node.right)) smallest = Math.min(smallest, value);
            if (smallest <= node.val) return false;
        }
        nodes.push(node.left);
        nodes.push(node.right);
    }
    return true;
}
