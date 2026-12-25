function getAllElements(root1, root2) {
    const values = [];
    for (const root of [root1, root2]) {
        const stack = root ? [root] : [];
        while (stack.length > 0) {
            const node = stack.pop();
            values.push(node.val);
            if (node.left) stack.push(node.left);
            if (node.right) stack.push(node.right);
        }
    }
    return values.sort((a, b) => a - b);
}
