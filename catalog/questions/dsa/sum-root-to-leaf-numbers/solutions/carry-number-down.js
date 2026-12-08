function sumNumbers(root) {
    let total = 0;
    const stack = [[root, root.val]];
    while (stack.length > 0) {
        const [node, number] = stack.pop();
        if (!node.left && !node.right) {
            total += number;
            continue;
        }
        if (node.right) stack.push([node.right, number * 10 + node.right.val]);
        if (node.left) stack.push([node.left, number * 10 + node.left.val]);
    }
    return total;
}
