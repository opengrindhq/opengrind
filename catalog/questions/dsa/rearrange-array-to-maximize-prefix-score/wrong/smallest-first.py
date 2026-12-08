def max_score(nums: list[int]) -> int:
    # Wrong on purpose: adds the values from smallest to largest.
    total = 0
    score = 0
    for x in sorted(nums):
        total += x
        if total > 0:
            score += 1
    return score
