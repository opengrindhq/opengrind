def max_y_sum(x: list[int], y: list[int]) -> int:
    best = {}  # x-value -> largest y seen with it
    for i in range(len(x)):
        key, value = x[i], y[i]
        old = best.get(key)
        if old is None or value > old:
            best[key] = value

    if len(best) < 3:
        return -1
    values = sorted(best.values(), reverse=True)
    total = 0
    for rank in range(3):
        total += values[rank]
    return total
