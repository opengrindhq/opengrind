def all_possible_f_b_t(n: int) -> list[TreeNode]:
    # Wrong on purpose: only tries the split where both sides hold the same number of nodes.
    memo: dict[int, list[TreeNode]] = {}

    def build(m: int) -> list[TreeNode]:
        if m % 2 == 0:
            return []
        if m == 1:
            return [TreeNode(0, None, None)]
        if m not in memo:
            half = (m - 1) // 2
            trees = []
            if half % 2 == 1:
                for left_tree in build(half):
                    for right_tree in build(half):
                        trees.append(TreeNode(0, left_tree, right_tree))
            memo[m] = trees
        return memo[m]

    return build(n)
