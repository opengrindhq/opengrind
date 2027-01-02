def filter_rows(rows: list[list[str]], column: int, op: str, value: str) -> list[list[str]]:
    i = 0
    while i < len(rows):
        cell = rows[i][column]
        if op == 'EQ':
            keep = cell == value
        elif op == 'LT':
            keep = cell < value
        elif op == 'GT':
            keep = cell > value
        else:
            keep = value in cell
        if keep:
            i += 1
        else:
            moved = len(rows) - 1 - i
            # Close the gap: every later row moves one place forward.
            for j in range(i, i + moved):
                rows[j] = rows[j + 1]
            rows.pop()
    return rows
