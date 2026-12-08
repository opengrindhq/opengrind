def build_tree(pre: list[int], leaf: list[bool]):
    pos = [0]

    def build():
        i = pos[0]
        pos[0] += 1
        if leaf[i]:
            return TreeNode(pre[i], None, None)
        left = build()
        right = build()
        return TreeNode(pre[i], left, right)

    return build()
