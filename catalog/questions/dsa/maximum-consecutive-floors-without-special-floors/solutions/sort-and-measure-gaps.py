def max_consecutive(bottom: int, top: int, special: list[int]) -> int:
    best = 0
    prev = bottom - 1  # a sentinel just below the range
    for cur in sorted(special) + [top + 1]:  # and one just above it
        best = max(best, cur - prev - 1)
        prev = cur
    return best
