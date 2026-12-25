function subtreeValues(top) {
    const values = [];
    const stack = [top];
    while (stack.length > 0) {
        const current = stack.pop();
        values.push(current.val);
        if (current.left) stack.push(current.left);
        if (current.right) stack.push(current.right);
    }
    return values;
}

/**
 * @param {TreeNode} root
 * @return {number[]}
 */
function findFrequentTreeSum(root) {
    const counts = new Map();
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        const walked = subtreeValues(node); // the whole subtree, read again for every node above it too
        let total = 0;
        for (const value of walked) total += value;
        const count = (counts.get(total) || 0) + 1;
        counts.set(total, count);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    let best = 0;
    for (const c of counts.values()) best = Math.max(best, c);
    const result = [];
    for (const [total, c] of counts) {
        if (c === best) result.push(total);
    }
    return result;
}
