def max_ties(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: adds each step's tie range without removing values shared with the previous observation.
    ties = 0
    prev_a = prev_b = 0
    for x, y in zip(a, b):
        low = max(prev_a, prev_b)
        high = min(x, y)
        if high >= low:
            ties += high - low + 1
        prev_a, prev_b = x, y
    return ties
