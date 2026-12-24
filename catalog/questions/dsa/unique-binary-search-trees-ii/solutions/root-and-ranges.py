def generate_trees(n: int) -> list[TreeNode]:
    def build(low, high):
        # An empty range gives one empty tree, so a missing child is allowed.
        if low > high:
            return [None]
        trees = []
        for root in range(low, high + 1):
            lefts = build(low, root - 1)
            rights = build(root + 1, high)
            for left in lefts:
                for right in rights:
                    tree = TreeNode(root, left, right)
                    trees.append(tree)
        return trees

    trees = build(1, n)
    return trees
