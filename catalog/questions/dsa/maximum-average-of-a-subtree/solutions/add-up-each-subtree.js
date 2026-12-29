function maxAverage(root) {
    let best = -Infinity;
    const tops = [root];
    while (tops.length > 0) {
        const top = tops.pop();
        // Add up the whole subtree under this top, from nothing.
        let total = 0;
        let count = 0;
        const stack = [top];
        while (stack.length > 0) {
            const node = stack.pop();
            total += node.val;
            count += 1;
            if (node.left) stack.push(node.left);
            if (node.right) stack.push(node.right);
        }
        const average = total / count;
        best = Math.max(best, average);
        if (top.right) tops.push(top.right);
        if (top.left) tops.push(top.left);
    }
    return best;
}
