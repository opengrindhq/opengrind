def path_to_node(levels: list[int], x: int) -> list[int]:
    parent = {levels[0]: -1}
    queue = [levels[0]]
    head = 0
    idx = 1
    while head < len(queue):
        node = queue[head]
        head += 1
        for child in (levels[idx], levels[idx + 1]):
            if child != -1:
                parent[child] = node
                queue.append(child)
        idx += 2
    path = []
    node = x
    while node != -1:
        path.append(node)
        node = parent[node]
    path.reverse()
    return path
