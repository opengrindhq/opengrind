def btree_game_winning_move(root, n: int, x: int) -> bool:
    # Wrong on purpose: only the two subtrees under x are counted, so the part above x is ignored.
    sides = {}

    def subtree_size(node):
        if node is None:
            return 0
        left = subtree_size(node.left)
        right = subtree_size(node.right)
        if node.val == x:
            sides["left"], sides["right"] = left, right
        return 1 + left + right

    subtree_size(root)
    return max(sides["left"], sides["right"]) > n // 2
