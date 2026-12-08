def filter_rows(rows: list[list[str]], column: int, op: str, value: str) -> list[list[str]]:
    # Wrong on purpose: CONTAINS only checks the start of the cell.
    result = []
    for row in rows:
        cell = row[column]
        if op == 'EQ':
            keep = cell == value
        elif op == 'LT':
            keep = cell < value
        elif op == 'GT':
            keep = cell > value
        else:
            keep = cell.startswith(value)
        if keep:
            result.append(row)
    return result
