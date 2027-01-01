def diamond(n: int) -> list[str]:
    width = 2 * n - 1
    middle = n - 1
    canvas = [[' '] * width for _ in range(width)]
    for r in range(width):
        row_away = abs(r - middle)
        for c in range(width):
            col_away = abs(c - middle)
            away = row_away + col_away
            if away <= middle:
                p = c - row_away
                digit = p % 9 + 1
                canvas[r][c] = str(digit)
    lines = []
    for cells in canvas:
        lines.append(''.join(cells).rstrip())
    return lines
