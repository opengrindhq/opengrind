def build_tree(pre, leaf):
    # Wrong on purpose: the right subtree restarts at the node after the root, not after the left subtree.
    pos = 0

    def build():
        nonlocal pos
        i = pos
        pos += 1
        value = pre[i]
        if leaf[i]:
            return TreeNode(value, None, None)
        left = build()
        pos = i + 1
        right = build()
        return TreeNode(value, left, right)

    return build()
