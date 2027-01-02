def max_squared_index_sum(x: list[int]) -> int:
    # Wrong on purpose: each position takes the value left that is farthest from it.
    left = list(x)
    total = 0
    for i in range(len(x)):
        pick = max(left, key=lambda v: abs(v - i))
        left.remove(pick)
        total += (pick - i) ** 2
    return total
