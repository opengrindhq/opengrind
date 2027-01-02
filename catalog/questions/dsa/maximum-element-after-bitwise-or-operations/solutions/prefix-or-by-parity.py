def max_after_or(a: list[int]) -> int:
    or_by_parity = [0, 0]
    best = 0
    for i, x in enumerate(a):
        carried = or_by_parity[i % 2]
        reach = carried | x
        or_by_parity[i % 2] = reach
        best = max(best, reach)
    return best
