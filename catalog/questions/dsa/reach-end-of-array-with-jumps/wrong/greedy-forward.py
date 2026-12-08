def can_reach_end(cells: list[bool], m: int) -> bool:
    # Wrong on purpose: take the big jump whenever it is safe, otherwise step forward, never back.
    n = len(cells)
    i = 0
    while i < n - 1:
        if i + m < n and cells[i + m]:
            i += m
        elif cells[i + 1]:
            i += 1
        else:
            return False
    return True
