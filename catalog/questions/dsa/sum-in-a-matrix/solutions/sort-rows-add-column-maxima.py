def matrix_sum(nums: list[list[int]]) -> int:
    rows = [sorted(row, reverse=True) for row in nums]
    width = max(len(row) for row in rows)
    score = 0
    for j in range(width):
        score += max(row[j] for row in rows if j < len(row))
    return score
