def max_y_sum(x: list[int], y: list[int]) -> int:
    # Wrong on purpose: adds the three largest y-values without looking at their x-values.
    if len(set(x)) < 3:
        return -1
    return sum(sorted(y, reverse=True)[:3])
