def get_maximum_generated(n: int) -> int:
    # Wrong on purpose: an odd index doubles the earlier value instead of adding its neighbour.
    if n == 0:
        return 0
    values = [0] * (n + 1)
    values[1] = 1
    for k in range(2, n + 1):
        if k % 2 == 0:
            values[k] = values[k // 2]
        else:
            values[k] = values[k // 2] * 2
    return max(values)
