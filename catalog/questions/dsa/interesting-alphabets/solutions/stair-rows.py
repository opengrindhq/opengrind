def letter_rows(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        first = n - i
        row = ''
        for j in range(first, n):
            letter = chr(ord('A') + j)
            row += letter
        rows.append(row)
    return rows
