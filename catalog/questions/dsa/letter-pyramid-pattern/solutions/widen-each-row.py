def print_pyramid(n: int) -> list[str]:
    width = 2 * n - 1
    rows = [' '.join(chr(ord('A') + k) for k in range(i)) for i in range(1, n + 1)]
    for i in range(1, n + 1):
        row = rows[i - 1]
        while len(row) < width:
            row = ' ' + row + ' '  # copies the whole row to add two spaces
            rows[i - 1] = row
    return rows
