function cloneTree(root) {
    if (!root) return null;
    const copyRoot = new Node(root.val, []);
    const stack = [[root, copyRoot]];
    while (stack.length > 0) {
        const [original, copy] = stack.pop();
        for (const child of original.children) {
            const childCopy = new Node(child.val, []);
            copy.children.push(childCopy);
            stack.push([child, childCopy]);
        }
    }
    return copyRoot;
}
