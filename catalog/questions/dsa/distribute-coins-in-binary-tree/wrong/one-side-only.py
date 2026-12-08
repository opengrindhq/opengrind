def distribute_coins(root):
    # Wrong on purpose: only the busier child edge is counted.
    moves = 0

    def settle(node):
        nonlocal moves
        if node is None:
            return 0
        left = settle(node.left)
        right = settle(node.right)
        moves += max(abs(left), abs(right))
        return node.val + left + right - 1

    settle(root)
    return moves
