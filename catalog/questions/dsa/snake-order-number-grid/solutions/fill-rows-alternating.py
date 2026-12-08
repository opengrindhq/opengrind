def snake_grid(n: int) -> list[str]:
    rows = []
    for r in range(n):
        start = r * n + 1
        vals = list(range(start, start + n))
        if r % 2 == 1:
            vals.reverse()
        rows.append(' '.join(str(v) for v in vals))
    return rows
