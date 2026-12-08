def alphabet_triangle(n: int) -> list[str]:
    # Wrong on purpose: returns one empty row when n is 0.
    if n == 0:
        return ['']
    rows = []
    for i in range(1, n + 1):
        rows.append(''.join(chr(ord('A') + i - 1 + k) for k in range(i)))
    return rows
