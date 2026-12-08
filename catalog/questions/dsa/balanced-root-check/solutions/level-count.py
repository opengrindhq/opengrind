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
        if values[nxt] != -1:
            left[node] = nxt
            order.append(nxt)
        nxt += 1
        if values[nxt] != -1:
            right[node] = nxt
            order.append(nxt)
        nxt += 1

    def levels(start: int) -> int:
        count = 0
        frontier = [start] if start != -1 else []
        while frontier:
            count += 1
            frontier = [c for x in frontier for c in (left[x], right[x]) if c != -1]
        return count

    return levels(left[0]) == levels(right[0])
