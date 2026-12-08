def triangle_pattern(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        rows.append(str(i) * i)
    return rows
