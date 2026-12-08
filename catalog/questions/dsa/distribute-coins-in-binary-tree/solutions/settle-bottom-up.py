def distribute_coins(root):
    moves = 0

    def settle(node):
        # The coins this branch sends up. A negative value means it needs coins from above.
        nonlocal moves
        if node is None:
            return 0
        left = settle(node.left)
        right = settle(node.right)
        moves += abs(left) + abs(right)
        return node.val + left + right - 1

    settle(root)
    return moves
