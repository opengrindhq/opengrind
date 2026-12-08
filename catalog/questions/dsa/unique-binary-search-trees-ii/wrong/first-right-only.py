def generate_trees(n: int) -> list[TreeNode]:
    # Wrong on purpose: each left tree is paired with only the first right tree.
    def build(low, high):
        if low > high:
            return [None]
        trees = []
        for root in range(low, high + 1):
            rights = build(root + 1, high)
            for left in build(low, root - 1):
                trees.append(TreeNode(root, left, rights[0]))
        return trees

    return build(1, n)
