def distribute_coins(root):
    # Wrong on purpose: coins that travel down are never counted.
    moves = 0

    def settle(node):
        nonlocal moves
        if node is None:
            return 0
        left = settle(node.left)
        right = settle(node.right)
        moves += max(left, 0) + max(right, 0)
        return node.val + left + right - 1

    settle(root)
    return moves
