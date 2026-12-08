def maximum_amount(coins: list[list[int]]) -> int:
    m, n = len(coins), len(coins[0])
    best = None
    values = []

    def walk(i: int, j: int) -> None:
        nonlocal best
        values.append(coins[i][j])
        if (i, j) == (m - 1, n - 1):
            total = sum(values)
            robbers = sorted(v for v in values if v < 0)
            for v in robbers[:2]:
                total -= v
            if best is None or total > best:
                best = total
        else:
            if i + 1 < m:
                walk(i + 1, j)
            if j + 1 < n:
                walk(i, j + 1)
        values.pop()

    walk(0, 0)
    return best
