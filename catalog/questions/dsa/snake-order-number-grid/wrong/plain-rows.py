def snake_grid(n: int) -> list[str]:
    # Wrong on purpose: the flip is counted from the bottom row, which only matches when n is odd.
    rows = []
    for r in range(n):
        vals = list(range(r * n + 1, r * n + n + 1))
        if (n - 1 - r) % 2 == 1:
            vals.reverse()
        rows.append(' '.join(str(v) for v in vals))
    return rows
