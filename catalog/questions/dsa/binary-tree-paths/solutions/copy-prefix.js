function binaryTreePaths(root) {
    const paths = [];
    function walk(node, soFar) {
        const here = soFar === null ? String(node.val) : soFar + "->" + node.val;
        if (!node.left && !node.right) {
            paths.push(here);
            return;
        }
        if (node.left) walk(node.left, here);
        if (node.right) walk(node.right, here);
    }
    if (root) walk(root, null);
    return paths;
}
