def max_squared_index_sum(x: list[int]) -> int:
    total = 0
    for i, v in enumerate(sorted(x, reverse=True)):
        total += (v - i) ** 2
    return total
