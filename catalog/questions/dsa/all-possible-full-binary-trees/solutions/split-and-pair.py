def all_possible_f_b_t(n: int) -> list[TreeNode]:
    memo: dict[int, list[TreeNode]] = {}

    def build(m: int) -> list[TreeNode]:
        if m % 2 == 0:
            return []
        if m == 1:
            return [TreeNode(0, None, None)]
        if m not in memo:
            trees = []
            for left in range(1, m - 1, 2):
                right = m - 1 - left
                left_trees = build(left)
                right_trees = build(right)
                for left_tree in left_trees:
                    for right_tree in right_trees:
                        tree = TreeNode(0, left_tree, right_tree)
                        trees.append(tree)
            memo[m] = trees
        return memo[m]

    return build(n)
