def letter_rows(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        row = ''
        for j in range(n):
            letter = chr(ord('A') + j)
            back = n - j
            if back <= i:
                row += letter
        rows.append(row)
    return rows
