def equal_side_heights(values: list[int]) -> bool:
    if values[0] == -1:
        return True
    parent = [-1] * len(values)
    order = [0]
    head = 0
    nxt = 1
    while head < len(order):
        node = order[head]
        head += 1
        for entry in (nxt, nxt + 1):
            if values[entry] != -1:
                parent[entry] = node
                order.append(entry)
        nxt += 2

    left_height = 0
    right_height = 0
    for bottom in order[1:]:
        top = bottom
        depth = 1
        while parent[top] != 0:
            top = parent[top]
            depth += 1
        if top == 1:
            left_height = max(left_height, depth)
        else:
            right_height = max(right_height, depth)
    return left_height == right_height
