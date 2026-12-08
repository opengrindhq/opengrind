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

    # Spread from the start one ring at a time. The last ring reached is the answer.
    dist = {start: 0}
    queue = [start]
    head = 0
    while head < len(queue):
        v = queue[head]
        head += 1
        for w in neighbours[v]:
            if w not in dist:
                dist[w] = dist[v] + 1
                queue.append(w)
    return max(dist.values())
