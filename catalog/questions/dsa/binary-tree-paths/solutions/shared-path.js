function binaryTreePaths(root) {
    const paths = [];
    const values = [];
    function walk(node) {
        values.push(String(node.val));
        if (!node.left && !node.right) {
            paths.push(values.join("->"));
        } else {
            if (node.left) walk(node.left);
            if (node.right) walk(node.right);
        }
        values.pop();
    }
    if (root) walk(root);
    return paths;
}
