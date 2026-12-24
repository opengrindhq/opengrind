/**
 * @param {TreeNode} root
 * @return {number}
 */
function longestZigZag(root) {
    // Counts the steps of the zigzag that leaves node towards one side, until the next side has no child.
    const walk = (node, toLeft) => {
        let steps = 0;
        while (true) {
            const child = toLeft ? node.left : node.right;
            if (!child) return steps;
            node = child;
            steps++;
            toLeft = !toLeft;
        }
    };

    if (root === null) return 0;
    let best = 0;
    const stack = [root];
    while (stack.length > 0) {
        const start = stack.pop();
        const goLeft = walk(start, true);
        const goRight = walk(start, false);
        best = Math.max(best, goLeft, goRight);
        if (start.left) stack.push(start.left);
        if (start.right) stack.push(start.right);
    }
    return best;
}
