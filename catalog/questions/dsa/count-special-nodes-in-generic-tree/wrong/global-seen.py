def count_special_nodes(encoding: list[int]) -> int:
    # Wrong on purpose: a value counts once for the whole walk, so a repeat in a sibling branch hides a node.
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
    seen = set()
    count = 0
    stack = [0]
    while stack:
        item = stack.pop()
        v = values[item]
        if v not in seen:
            seen.add(v)
            count += 1
        stack.extend(children[item])
    return count
