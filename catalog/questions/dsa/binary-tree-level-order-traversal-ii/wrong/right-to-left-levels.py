def level_order_bottom(root: TreeNode) -> list[list[int]]:
    # Wrong on purpose: adds the right child first, so every row reads right to left.
    levels = []
    frontier = [root] if root else []
    while frontier:
        levels.append([node.val for node in frontier])
        next_frontier = []
        for node in frontier:
            if node.right:
                next_frontier.append(node.right)
            if node.left:
                next_frontier.append(node.left)
        frontier = next_frontier
    levels.reverse()
    return levels
