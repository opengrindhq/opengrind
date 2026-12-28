def max_score(nums: list[int]) -> int:
    order = sorted(nums, reverse=True)
    total = 0
    score = 0
    for x in order:
        total += x
        if total > 0:
            score += 1
    return score
