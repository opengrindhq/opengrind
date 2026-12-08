def amount_of_time(root, start: int) -> int:
    # Wrong on purpose: the depth of the whole tree from its root, whatever the start is.
    best = 0
    frontier = [(root, 0)]
    while frontier:
        node, d = frontier.pop()
        best = max(best, d)
        for child in (node.left, node.right):
            if child is not None:
                frontier.append((child, d + 1))
    return best
