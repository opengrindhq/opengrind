def split_bst(root, target):
    # Wrong on purpose: the two parts are rebuilt from sorted values, so the original shape is lost.
    small, big = [], []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        (small if node.val <= target else big).append(node.val)
        stack.append(node.left)
        stack.append(node.right)

    def build(vals):
        top = None
        last = None
        for v in sorted(vals):
            node = TreeNode(v, None, None)
            if top is None:
                top = node
            else:
                last.right = node
            last = node
        return top

    return [build(small), build(big)]
