def max_consecutive(bottom: int, top: int, special: list[int]) -> int:
    floors = sorted(special)
    floors.append(top + 1)  # a sentinel just above the range
    best = 0
    prev = bottom - 1  # and one just below it
    for cur in floors:
        plain = cur - prev - 1
        best = max(best, plain)
        prev = cur
    return best
