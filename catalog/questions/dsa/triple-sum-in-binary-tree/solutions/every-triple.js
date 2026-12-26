function hasTripleSum(root, x) {
    const values = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (node === null || node === undefined) continue;
        values.push(node.val);
        stack.push(node.left, node.right);
    }
    const n = values.length;
    for (let i = 0; i < n; i++) {
        for (let j = i + 1; j < n; j++) {
            for (let k = j + 1; k < n; k++) {
                const total = values[i] + values[j] + values[k];
                if (total === x) return true;
            }
        }
    }
    return false;
}
