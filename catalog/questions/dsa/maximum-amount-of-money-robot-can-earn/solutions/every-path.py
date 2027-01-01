def maximum_amount(coins: list[list[int]]) -> int:
    m, n = len(coins), len(coins[0])
    best = None
    values = []  # The numbers on this route so far.

    def walk(i: int, j: int) -> None:
        nonlocal best
        v = coins[i][j]
        values.append(v)
        finish = i == m - 1 and j == n - 1
        if finish:
            plain = sum(values)
            stopped = sorted(x for x in values if x < 0)[:2]  # The two robbers who take the most.
            total = plain - sum(stopped)
            if best is None or total > best:
                best = total
        reached = (i, j)  # The cell just handled, for the picture.
        if i + 1 < m:
            move = "down"  # The move's name, for the picture.
            walk(i + 1, j)
        if j + 1 < n:
            move = "right"
            walk(i, j + 1)
        values.pop()

    walk(0, 0)
    return best
