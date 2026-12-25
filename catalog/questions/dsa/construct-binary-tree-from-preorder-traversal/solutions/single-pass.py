def build_tree(pre: list[int], leaf: list[bool]):
    pos = 0

    def build():
        nonlocal pos
        i = pos
        # Move on before building the children: they read from here.
        pos += 1
        value = pre[i]
        if leaf[i]:
            return TreeNode(value, None, None)
        left = build()
        # The left subtree is complete, so pos is now at the first value of the right one.
        right = build()
        return TreeNode(value, left, right)

    return build()
