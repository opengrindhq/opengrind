function pseudoPalindromicPaths(root) {
    let count = 0;
    // Each entry is a node and the mask handed down to it: bit d is 1 when digit d has an odd count above the node.
    const stack = [[root, 0]];
    while (stack.length > 0) {
        const [node, above] = stack.pop();
        const digit = node.val;
        const odd = above ^ (1 << digit);  // flip this digit's bit
        if (!node.left && !node.right) {
            const lower = odd - 1;
            const rest = odd & lower;  // the lowest 1 is gone, so nothing is left if it was the only one
            if (rest === 0) count++;
        } else {
            if (node.left) stack.push([node.left, odd]);
            if (node.right) stack.push([node.right, odd]);
        }
    }
    return count;
}
