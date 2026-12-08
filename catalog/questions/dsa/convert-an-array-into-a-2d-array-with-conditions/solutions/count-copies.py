def find_matrix(nums: list[int]) -> list[list[int]]:
    rows: list[list[int]] = []
    placed: dict[int, int] = {}  # value -> copies placed so far
    for x in nums:
        r = placed.get(x, 0)
        if r == len(rows):
            rows.append([])
        rows[r].append(x)
        placed[x] = r + 1
    return rows
