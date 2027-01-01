def alphabet_triangle(n: int) -> list[str]:
    # Wrong on purpose: the position never goes back, so each row carries on from the row above.
    rows = []
    position = 0
    for i in range(1, n + 1):
        row = ''
        for k in range(i):
            row += chr(ord('A') + position)
            position += 1
        rows.append(row)
    return rows
