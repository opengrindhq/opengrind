def equal_side_heights(values: list[int]) -> bool:
    if values[0] == -1:
        return True
    n = len(values)
    left = [-1] * n
    right = [-1] * n
    order = [0]
    head = 0
    nxt = 1
    while head < len(order):
        node = order[head]
        head += 1
        left_entry = nxt
        right_entry = nxt + 1
        nxt += 2
        if values[left_entry] != -1:
            left[node] = left_entry
            order.append(left_entry)
        if values[right_entry] != -1:
            right[node] = right_entry
            order.append(right_entry)

    heights = []
    for start in (left[0], right[0]):
        count = 0
        below = [start] if start != -1 else []
        while below:
            layer = below
            count += 1
            below = [c for x in layer for c in (left[x], right[x]) if c != -1]
        heights.append(count)
    return heights[0] == heights[1]
