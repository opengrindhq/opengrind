function mirrorProductSum(root) {
    const MOD = 1000000007;
    if (root == null) return 0;
    let total = (root.val * root.val) % MOD;
    const pairs = [];
    if (root.left != null && root.right != null) pairs.push([root.left, root.right]);
    while (pairs.length > 0) {
        const [a, b] = pairs.pop();
        total = (total + 2 * a.val * b.val) % MOD;
        if (a.left != null && b.right != null) pairs.push([a.left, b.right]);
        if (a.right != null && b.left != null) pairs.push([a.right, b.left]);
    }
    return total;
}
