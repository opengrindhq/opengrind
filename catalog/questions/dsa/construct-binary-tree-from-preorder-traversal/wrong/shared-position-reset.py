def build_tree(pre, leaf):
    # Wrong on purpose: the right subtree restarts at the node after the root, not after the left subtree.
    pos = [0]

    def build():
        i = pos[0]
        pos[0] += 1
        if leaf[i]:
            return TreeNode(pre[i], None, None)
        left = build()
        pos[0] = i + 1
        right = build()
        return TreeNode(pre[i], left, right)

    return build()
