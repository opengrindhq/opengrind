def max_score(nums: list[int]) -> int:
    total = 0
    score = 0
    for x in sorted(nums, reverse=True):
        total += x
        if total > 0:
            score += 1
    return score
