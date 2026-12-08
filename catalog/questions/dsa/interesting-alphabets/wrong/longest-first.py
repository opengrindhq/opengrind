# Wrong on purpose: collects the rows from the longest to the shortest.
def letter_rows(n: int) -> list[str]:
    rows = []
    for i in range(n, 0, -1):
        rows.append(''.join(chr(ord('A') + j) for j in range(n - i, n)))
    return rows
