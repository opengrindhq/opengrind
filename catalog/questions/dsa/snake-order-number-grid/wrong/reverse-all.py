def snake_grid(n: int) -> list[str]:
    # Wrong on purpose: odd rows are reversed by sorting their numbers as text, so 10 sorts before 6.
    rows = []
    for r in range(n):
        vals = [str(v) for v in range(r * n + 1, r * n + n + 1)]
        if r % 2 == 1:
            vals.sort(reverse=True)
        rows.append(' '.join(vals))
    return rows
