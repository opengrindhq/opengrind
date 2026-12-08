def find_matrix(nums: list[int]) -> list[list[int]]:
    # Wrong on purpose: a new row starts only when the current row already holds the value.
    rows: list[list[int]] = [[]]
    for x in nums:
        if x in rows[-1]:
            rows.append([])
        rows[-1].append(x)
    return rows
