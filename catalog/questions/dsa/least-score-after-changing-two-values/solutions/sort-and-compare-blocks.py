def least_score(values: list[int]) -> int:
    ordered = sorted(values)
    n = len(ordered)
    # Two changed values can copy a kept value, which makes the low score 0.
    # What is left is the spread of n - 2 kept values, a block of neighbours in sorted order.
    return min(ordered[n - 3] - ordered[0], ordered[n - 2] - ordered[1], ordered[n - 1] - ordered[2])
