def get_maximum_generated(n: int) -> int:
    # Wrong on purpose: an odd index doubles the value at half, and never adds the one after it.
    if n == 0:
        return 0
    values = [0] * (n + 1)
    values[1] = 1
    for k in range(2, n + 1):
        half = k // 2
        if k % 2 == 0:
            values[k] = values[half]
        else:
            values[k] = values[half] * 2
    return max(values)
