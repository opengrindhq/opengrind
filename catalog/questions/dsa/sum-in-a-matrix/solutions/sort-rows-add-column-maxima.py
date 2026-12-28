def matrix_sum(nums: list[list[int]]) -> int:
    # Largest to smallest: column j holds what each row hands out in round j + 1.
    rows = []
    width = 0
    for row in nums:
        rows.append(sorted(row, reverse=True))
        width = max(width, len(row))
    score = 0
    for j in range(width):
        best = 0
        for r in range(len(rows)):
            if j < len(rows[r]):
                best = max(best, rows[r][j])
        score += best
    return score
