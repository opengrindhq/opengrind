def distribute_coins(root):
    moves = 0

    def settle(node):
        # The coins this branch sends up. A negative value means it needs coins from above.
        nonlocal moves
        if node is None:
            return 0
        left = settle(node.left)
        right = settle(node.right)
        left_moves = abs(left)
        right_moves = abs(right)
        moves += left_moves + right_moves
        surplus = node.val + left + right - 1
        return surplus

    settle(root)
    return moves
