function postorder(root) {
    if (root === null) return [];
    const out = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        out.push(node.val);
        for (const child of node.children) stack.push(child); // the last child is on top, so it is taken next
    }
    const result = out.reverse();
    return result;
}
