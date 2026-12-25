from itertools import combinations


def max_subsequence(nums, k):
    best = None
    best_sum = None
    # Every way to choose k positions, each written from left to right.
    for pick in combinations(range(len(nums)), k):
        total = sum(nums[i] for i in pick)
        if best_sum is None or total > best_sum:
            best_sum = total
            best = pick
    return [nums[i] for i in best]
