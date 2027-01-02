def max_final(values: list[int]) -> int:
    # Wrong on purpose: always takes out the smallest inner value.
    row = list(values)
    while len(row) > 1:
        taken = min(range(1, len(row) - 1), key=lambda i: row[i])
        row[taken - 1:taken + 2] = [row[taken - 1] + row[taken + 1]]
    return row[0]
