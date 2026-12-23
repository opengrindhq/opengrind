def path_to_node(levels: list[int], x: int) -> list[int]:
    parent = {levels[0]: -1}  # the root has no parent
    queue = [levels[0]]
    head = 0
    idx = 1
    while head < len(queue):
        node = queue[head]
        head += 1
        left, right = levels[idx], levels[idx + 1]  # the next unread pair is this node's
        for child in (left, right):
            if child != -1:
                parent[child] = node
                queue.append(child)
        idx += 2
    path = []
    current = x
    while current != -1:
        path.append(current)
        current = parent[current]
    path.reverse()  # collected from x up, wanted from the root down
    return path
