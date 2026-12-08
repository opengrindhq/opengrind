def max_final(values: list[int]) -> int:
    total = values[0] + values[-1]
    for i in range(2, len(values) - 2, 2):
        total += max(0, values[i])
    return total
