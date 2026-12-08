def find_matrix(nums: list[int]) -> list[list[int]]:
    rows: list[list[int]] = []
    for x in nums:
        for row in rows:
            if x not in row:
                row.append(x)
                break
        else:
            rows.append([x])
    return rows
