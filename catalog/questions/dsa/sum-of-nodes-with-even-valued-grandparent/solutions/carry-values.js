function sumEvenGrandparent(root) {
    let total = 0;
    const stack = [[root, 1, 1]];
    while (stack.length > 0) {
        const [node, parent, grand] = stack.pop();
        if (node === null) continue;
        if (grand % 2 === 0) total += node.val;
        stack.push([node.left, node.val, parent]);
        stack.push([node.right, node.val, parent]);
    }
    return total;
}
