def equal_side_heights(values: list[int]) -> bool:
    # Wrong on purpose: demands that every node's two subtrees match, not only the root's.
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
        if values[nxt] != -1:
            left[node] = nxt
            order.append(nxt)
        nxt += 1
        if values[nxt] != -1:
            right[node] = nxt
            order.append(nxt)
        nxt += 1
    height = [0] * n
    for node in reversed(order):
        hl = height[left[node]] if left[node] != -1 else 0
        hr = height[right[node]] if right[node] != -1 else 0
        height[node] = 1 + max(hl, hr)
    for checked in order:
        left_depth = height[left[checked]] if left[checked] != -1 else 0
        right_depth = height[right[checked]] if right[checked] != -1 else 0
        if left_depth != right_depth:
            return False
    return True
