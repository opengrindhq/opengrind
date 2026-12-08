def print_pattern(n: int) -> list[str]:
    rows = []
    for i in range(1, n + 1):
        row = ['2'] * i
        row[0] = '1'
        row[-1] = '1'
        rows.append(''.join(row))
    return rows
