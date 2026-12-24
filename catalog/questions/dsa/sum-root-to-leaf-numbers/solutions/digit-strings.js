function sumNumbers(root) {
    let total = 0;
    const stack = [[root, String(root.val)]];
    while (stack.length > 0) {
        const [node, digits] = stack.pop();
        if (!node.left && !node.right) {
            total += Number(digits);
            continue;
        }
        if (node.right) stack.push([node.right, digits + node.right.val]);
        if (node.left) stack.push([node.left, digits + node.left.val]);
    }
    return total;
}
