def alphabet_triangle(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        start = i - 1
        row = ''
        for k in range(i):
            position = start + k
            row += chr(ord('A') + position)
        rows.append(row)
    return rows
