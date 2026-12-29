def can_reach_end(cells: list[bool], m: int) -> bool:
    # Wrong on purpose: take the big jump whenever it is safe, otherwise step forward, never back.
    n = len(cells)
    i = 0
    while i < n - 1:
        jump = i + m
        step = i + 1
        if jump < n and cells[jump]:
            i = jump
        elif cells[step]:
            i = step
        else:
            return False
    return True
