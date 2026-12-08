def get_maximum_generated(n: int) -> int:
    # Wrong on purpose: the loop stops one short, so the entry at index n is never filled or checked.
    if n == 0:
        return 0
    values = [0] * (n + 1)
    values[1] = 1
    best = 1
    for k in range(2, n):
        if k % 2 == 0:
            values[k] = values[k // 2]
        else:
            values[k] = values[k // 2] + values[k // 2 + 1]
        best = max(best, values[k])
    return best
