def count_special_nodes(encoding: list[int]) -> int:
    values = [encoding[0]]
    children = [[]]
    queue = [0]
    pos = 1
    head = 0
    while head < len(queue):
        node = queue[head]
        head += 1
        k = encoding[pos]
        pos += 1
        for _ in range(k):
            values.append(encoding[pos])
            pos += 1
            children.append([])
            child = len(values) - 1
            children[node].append(child)
            queue.append(child)
    count = 0
    path = set()
    stack = [0]
    while stack:
        item = stack.pop()
        if item < 0:
            node = ~item
            path.discard(values[node])
            continue
        v = values[item]
        if v in path:
            continue
        path.add(v)
        count += 1
        stack.append(~item)
        stack.extend(children[item])
    return count
