function pseudoPalindromicPaths(root) {
    let count = 0;
    // Each entry is a node and the odd-count digits above it, one bit per digit.
    const stack = [[root, 0]];
    while (stack.length > 0) {
        const [node, mask] = stack.pop();
        const odd = mask ^ (1 << node.val);
        if (!node.left && !node.right) {
            if ((odd & (odd - 1)) === 0) count++;  // zero bits or one bit set
        } else {
            if (node.left) stack.push([node.left, odd]);
            if (node.right) stack.push([node.right, odd]);
        }
    }
    return count;
}
