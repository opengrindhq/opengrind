def max_after_or(a: list[int]) -> int:
    or_by_parity = [0, 0]
    best = 0
    for i, x in enumerate(a):
        or_by_parity[i % 2] |= x
        best = max(best, or_by_parity[i % 2])
    return best
