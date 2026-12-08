def min_increments(values: list[int]) -> int:
    # Wrong on purpose: counts clashing pairs, as if each pair needed its own increase.
    return sum(1 for i in range(len(values) - 1) if values[i] == values[i + 1])
