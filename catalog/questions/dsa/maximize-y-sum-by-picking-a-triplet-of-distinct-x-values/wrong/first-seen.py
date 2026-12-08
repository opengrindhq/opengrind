def max_y_sum(x: list[int], y: list[int]) -> int:
    # Wrong on purpose: keeps the first y seen for each x-value instead of the largest.
    first = {}
    for a, b in zip(x, y):
        first.setdefault(a, b)
    values = sorted(first.values(), reverse=True)
    return sum(values[:3]) if len(values) >= 3 else -1
