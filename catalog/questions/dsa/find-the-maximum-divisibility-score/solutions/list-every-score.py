def max_div_score(nums: list[int], divisors: list[int]) -> int:
    scores = []
    for d in divisors:
        score = 0
        for x in nums:
            remainder = x % d
            if remainder == 0:
                score += 1
        scores.append(score)
    top = max(scores)
    best_div = -1
    for i, d in enumerate(divisors):
        # Among the divisors with the top score, keep the smallest.
        if scores[i] == top and (best_div == -1 or d < best_div):
            best_div = d
    return best_div
