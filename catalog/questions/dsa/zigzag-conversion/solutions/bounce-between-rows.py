def convert(s: str, num_rows: int) -> str:
    if num_rows == 1:
        return s
    rows = [[] for _ in range(num_rows)]
    row, step = 0, 1
    for ch in s:
        rows[row].append(ch)
        # Turn around at the top and at the bottom.
        if row == 0:
            step = 1
        elif row == num_rows - 1:
            step = -1
        row += step
    return "".join("".join(r) for r in rows)
