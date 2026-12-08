def alphabet_triangle(n: int) -> list[str]:
    # Wrong on purpose: the loop stops one row early.
    rows = []
    for i in range(1, n):
        rows.append(''.join(chr(ord('A') + i - 1 + k) for k in range(i)))
    return rows
