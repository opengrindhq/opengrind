def triangle_pattern(n: int) -> list[str]:
    # Wrong on purpose: the row number becomes one character, so rows 10 and up come out as symbols.
    rows = []
    for i in range(1, n + 1):
        symbol = chr(ord('0') + i)
        row = symbol * i
        rows.append(row)
    return rows
