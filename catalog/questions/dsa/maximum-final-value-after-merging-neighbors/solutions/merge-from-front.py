def max_final(values: list[int]) -> int:
    row = list(values)
    while len(row) > 1:
        # An inner value at position 2 that adds nothing is taken out. Otherwise it joins position 0.
        taken = 2 if len(row) > 3 and row[2] <= 0 else 1
        joined = row[taken - 1] + row[taken + 1]
        row[taken - 1:taken + 2] = [joined]
    return row[0]
