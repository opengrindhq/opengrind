function countInRange(root, lows, highs) {
    const out = [];
    for (let i = 0; i < lows.length; i++) {
        const low = lows[i], high = highs[i];
        let count = 0;
        // Look at every node, in any order.
        const stack = [root];
        while (stack.length > 0) {
            const node = stack.pop();
            if (node == null) continue;
            if (low <= node.val && node.val <= high) count++;
            stack.push(node.left);
            stack.push(node.right);
        }
        out.push(count);
    }
    return out;
}
