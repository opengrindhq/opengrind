function validateBinaryTreeNodes(n, leftChild, rightChild) {
    for (let root = 0; root < n; root++) {
        const seen = new Set();
        const stack = [root];
        let repeated = false;
        while (stack.length > 0) {
            const node = stack.pop();
            if (seen.has(node)) {
                repeated = true;
                break;
            }
            seen.add(node);
            for (const child of [leftChild[node], rightChild[node]]) {
                if (child !== -1) stack.push(child);
            }
        }
        const reached = seen.size;
        if (!repeated && reached === n) return true;
    }
    return false;
}
