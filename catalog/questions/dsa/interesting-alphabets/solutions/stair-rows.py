def letter_rows(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        rows.append(''.join(chr(ord('A') + j) for j in range(n - i, n)))
    return rows
