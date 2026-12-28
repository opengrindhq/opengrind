function closestNodes(root, queries) {
    const values = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        values.push(node.val);
        if (node.left) stack.push(node.left);
        if (node.right) stack.push(node.right);
    }
    const answer = [];
    for (const q of queries) {
        let lower = -1;
        let upper = -1;
        for (const v of values) {
            if (v <= q && (lower === -1 || v > lower)) lower = v;
            if (v >= q && (upper === -1 || v < upper)) upper = v;
        }
        answer.push([lower, upper]);
    }
    return answer;
}
