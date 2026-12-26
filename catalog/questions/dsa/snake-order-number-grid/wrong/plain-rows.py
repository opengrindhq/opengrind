def snake_grid(n: int) -> list[str]:
    # Wrong on purpose: rows are counted from the bottom, which agrees with counting from the top only when n is odd.
    rows = []
    for r in range(n):
        vals = list(range(r * n + 1, r * n + n + 1))
        from_bottom = n - 1 - r
        if from_bottom % 2 == 1:
            vals.reverse()
        rows.append(' '.join(str(v) for v in vals))
    return rows
