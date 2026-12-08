function buildTree(pre, leaf) {
    let pos = 0;
    function build() {
        const i = pos++;
        if (leaf[i]) return new TreeNode(pre[i], null, null);
        const left = build();
        const right = build();
        return new TreeNode(pre[i], left, right);
    }
    return build();
}
