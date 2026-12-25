function buildTree(pre, leaf) {
    let pos = 0;

    function build() {
        const i = pos;
        // Move on before building the children: they read from here.
        pos++;
        const value = pre[i];
        if (leaf[i]) return new TreeNode(value, null, null);
        const left = build();
        // The left subtree is complete, so pos is now at the first value of the right one.
        const right = build();
        return new TreeNode(value, left, right);
    }

    return build();
}
