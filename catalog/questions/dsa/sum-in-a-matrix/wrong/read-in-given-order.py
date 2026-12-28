def matrix_sum(nums: list[list[int]]) -> int:
    # Wrong on purpose: reads each row in the order it was given, without sorting it first.
    width = max(len(row) for row in nums)
    score = 0
    for j in range(width):
        best = max(row[j] for row in nums if j < len(row))
        score += best
    return score
