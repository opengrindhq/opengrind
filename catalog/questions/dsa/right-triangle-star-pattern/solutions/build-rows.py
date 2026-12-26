def star_triangle(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        rows.append('*' * i)
    return rows
