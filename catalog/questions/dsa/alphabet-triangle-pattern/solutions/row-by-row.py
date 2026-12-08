def alphabet_triangle(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        start = i - 1
        rows.append(''.join(chr(ord('A') + start + k) for k in range(i)))
    return rows
