from itertools import accumulate, permutations


def max_score(nums: list[int]) -> int:
    best = 0
    for order in permutations(nums):
        totals = list(accumulate(order))
        score = 0
        for total in totals:
            if total > 0:
                score += 1
        best = max(best, score)
    return best
