def btree_game_winning_move(root, n: int, x: int) -> bool:
    # A node touches its parent and its children.
    touching = [[] for _ in range(n + 1)]
    nodes = [root]
    for node in nodes:  # the list grows as we walk it
        for child in (node.left, node.right):
            if child is not None:
                nodes.append(child)
                touching[node.val].append(child.val)
                touching[child.val].append(node.val)

    starts = [node for node in nodes if node.val != x]
    best = 0
    for start in starts:
        y = start.val
        # In each round red takes every free node it touches, then blue does the same.
        red, blue = {x}, {y}
        while len(red) + len(blue) < n:
            red |= {there for here in red for there in touching[here] if there not in blue}
            blue |= {there for here in blue for there in touching[here] if there not in red}
        best = max(best, len(blue))
    return best > n - best
