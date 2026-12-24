def distribute_coins(root):
    def branch(node):
        # Coins and nodes in the branch hanging from node, node included.
        if node is None:
            return 0, 0
        coins_l, nodes_l = branch(node.left)
        coins_r, nodes_r = branch(node.right)
        return node.val + coins_l + coins_r, 1 + nodes_l + nodes_r

    moves = 0

    def visit(node):
        # Price the edge above each child, then go down into that child.
        nonlocal moves
        if node is None:
            return
        for child in (node.left, node.right):
            if child is not None:
                coins, nodes = branch(child)
                gap = abs(coins - nodes)
                moves += gap
                visit(child)

    visit(root)
    return moves
