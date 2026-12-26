def magical_pattern(n: int) -> list[list[int]]:
    # Wrong on purpose: builds each row as text, one character per cell, then reads it back digit by digit.
    size = 2 * n - 1
    mid = n - 1
    rows = []
    for i in range(size):
        text = ''.join(str(min(abs(i - mid), abs(j - mid)) + 1) for j in range(size))
        rows.append([int(ch) for ch in text])
    return rows
