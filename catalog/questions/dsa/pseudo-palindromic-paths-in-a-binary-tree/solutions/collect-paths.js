function pseudoPalindromicPaths(root) {
    let count = 0;
    // Each entry is a node and the digits above it.
    const stack = [[root, []]];
    while (stack.length > 0) {
        const [node, above] = stack.pop();
        const path = [...above, node.val];  // a new copy at every node
        if (!node.left && !node.right) {
            const oddDigits = [];
            for (let d = 1; d <= 9; d++) {
                if (path.filter((x) => x === d).length % 2 === 1) oddDigits.push(d);
            }
            if (oddDigits.length <= 1) count++;
        } else {
            if (node.left) stack.push([node.left, path]);
            if (node.right) stack.push([node.right, path]);
        }
    }
    return count;
}
