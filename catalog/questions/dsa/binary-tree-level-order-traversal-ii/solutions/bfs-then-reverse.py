def level_order_bottom(root: TreeNode) -> list[list[int]]:
    levels = []
    frontier = [root] if root else []
    while frontier:
        levels.append([node.val for node in frontier])
        next_frontier = []
        for node in frontier:
            if node.left:
                next_frontier.append(node.left)
            if node.right:
                next_frontier.append(node.right)
        frontier = next_frontier
    levels.reverse()
    return levels
