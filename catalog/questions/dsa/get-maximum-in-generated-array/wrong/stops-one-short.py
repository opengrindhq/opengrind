def get_maximum_generated(n: int) -> int:
    # Wrong on purpose: the loop stops one short, so index n is never worked out or compared.
    if n == 0:
        return 0
    values = [0] * (n + 1)
    values[1] = 1
    best = 1
    for k in range(2, n):
        half = k // 2
        if k % 2 == 0:
            values[k] = values[half]
        else:
            after = half + 1
            values[k] = values[half] + values[after]
        best = max(best, values[k])
    return best
