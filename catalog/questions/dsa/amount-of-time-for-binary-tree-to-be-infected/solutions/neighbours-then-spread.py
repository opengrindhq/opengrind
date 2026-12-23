def amount_of_time(root, start: int) -> int:
    # Link every node to its parent and its children, in both directions.
    neighbours: dict[int, list[int]] = {}
    stack = [root]
    while stack:
        node = stack.pop()
        neighbours.setdefault(node.val, [])
        for child in (node.left, node.right):
            if child is not None:
                neighbours[node.val].append(child.val)
                neighbours.setdefault(child.val, []).append(node.val)
                stack.append(child)

    # Spread from the start, in the order nodes fall ill. The latest minute is the answer.
    dist = {start: 0}
    queue = [start]
    head = 0
    best = 0
    while head < len(queue):
        v = queue[head]
        head += 1
        minute = dist[v]
        later = minute + 1  # when the healthy neighbours of v fall ill
        near = neighbours[v]
        for w in near:
            if w not in dist:
                dist[w] = later
                best = max(best, later)
                queue.append(w)
    return best
