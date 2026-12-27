def btree_game_winning_move(root, n: int, x: int) -> bool:
    # Wrong on purpose: accepts a part of exactly n // 2 nodes, which only loses.
    sides = {}

    def subtree_size(node):
        if node is None:
            return 0
        left = subtree_size(node.left)
        right = subtree_size(node.right)
        if node.val == x:
            sides["left"], sides["right"] = left, right
        size = 1 + left + right
        return size

    subtree_size(root)
    above = n - 1 - sides["left"] - sides["right"]
    biggest = max(sides["left"], sides["right"], above)
    return n > 1 and biggest >= n // 2
