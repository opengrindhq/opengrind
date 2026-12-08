def generate_trees(n: int) -> list[TreeNode]:
    def build(low, high):
        # An empty range gives one empty tree, so a missing child is allowed.
        if low > high:
            return [None]
        trees = []
        for root in range(low, high + 1):
            for left in build(low, root - 1):
                for right in build(root + 1, high):
                    trees.append(TreeNode(root, left, right))
        return trees

    return build(1, n)
