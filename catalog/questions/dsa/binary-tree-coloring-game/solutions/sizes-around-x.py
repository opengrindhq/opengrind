def btree_game_winning_move(root, n: int, x: int) -> bool:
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
    above = n - 1 - sides["left"] - sides["right"]
    return max(sides["left"], sides["right"], above) > n // 2
