function mirrorProductSum(root) {
    const MOD = 1000000007;
    if (root == null) return 0;
    let total = 0;
    // Each node waits with the moves that reach it from the root.
    const todo = [[root, ""]];
    while (todo.length > 0) {
        const [node, path] = todo.pop();
        // Follow the same moves with left and right swapped.
        let mirror = root;
        for (const move of path) {
            mirror = move === "L" ? mirror.right : mirror.left;
        }
        const product = node.val * mirror.val;
        total = (total + product) % MOD;
        if (node.right != null) todo.push([node.right, path + "R"]);
        if (node.left != null) todo.push([node.left, path + "L"]);
    }
    return total;
}
