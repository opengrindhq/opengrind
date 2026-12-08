from itertools import permutations


def max_score(nums: list[int]) -> int:
    best = 0
    for order in permutations(nums):
        total = 0
        score = 0
        for x in order:
            total += x
            if total > 0:
                score += 1
        best = max(best, score)
    return best
