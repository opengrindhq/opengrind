def max_squared_index_sum(x: list[int]) -> int:
    # Wrong on purpose: pairs the smallest values with the first positions.
    total = 0
    for i, v in enumerate(sorted(x)):
        total += (v - i) ** 2
    return total
