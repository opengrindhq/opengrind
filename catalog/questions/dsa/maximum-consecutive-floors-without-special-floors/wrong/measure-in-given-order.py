def max_consecutive(bottom: int, top: int, special: list[int]) -> int:
    # Wrong on purpose: the gaps are measured in the order the list gives, not in floor order.
    best = 0
    prev = bottom - 1
    for cur in special + [top + 1]:
        best = max(best, cur - prev - 1)
        prev = cur
    return best
