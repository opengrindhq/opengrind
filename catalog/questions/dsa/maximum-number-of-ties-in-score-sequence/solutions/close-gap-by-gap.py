def max_ties(a: list[int], b: list[int]) -> int:
    ties = 0
    last = -1  # largest tie value already counted
    prev_a = prev_b = 0
    for x, y in zip(a, b):
        low = max(prev_a, prev_b, last + 1)
        high = min(x, y)
        if high >= low:
            ties += high - low + 1
            last = high
        prev_a, prev_b = x, y
    return ties
