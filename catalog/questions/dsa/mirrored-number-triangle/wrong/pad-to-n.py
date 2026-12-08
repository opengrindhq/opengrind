def pattern(n: int) -> list[str]:
    # Wrong on purpose: every row is padded to width n, as if the triangle were a fixed-width block.
    rows = []
    for i in range(1, n + 1):
        up = ''.join(str(d) for d in range(1, i + 1))
        down = ''.join(str(d) for d in range(i - 1, 0, -1))
        rows.append((up + down).rjust(n))
    return rows
