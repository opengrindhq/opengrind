def triangle_pattern(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        text = str(i)
        row = ""
        for k in range(i):
            row += text
        rows.append(row)
    return rows
