def pattern(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        up = ''.join(str(d) for d in range(1, i + 1))
        down = ''.join(str(d) for d in range(i - 1, 0, -1))
        rows.append(' ' * (n - i) + up + down)
    return rows
