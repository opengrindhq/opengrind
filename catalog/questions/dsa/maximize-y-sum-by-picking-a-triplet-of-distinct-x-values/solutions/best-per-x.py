def max_y_sum(x: list[int], y: list[int]) -> int:
    best = {}
    for a, b in zip(x, y):
        if a not in best or b > best[a]:
            best[a] = b
    values = sorted(best.values(), reverse=True)
    if len(values) < 3:
        return -1
    return values[0] + values[1] + values[2]
