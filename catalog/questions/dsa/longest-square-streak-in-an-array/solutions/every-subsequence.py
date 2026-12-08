from itertools import combinations


def longest_square_streak(nums: list[int]) -> int:
    best = -1
    for size in range(2, len(nums) + 1):
        for picked in combinations(nums, size):
            values = sorted(picked)
            if all(values[k + 1] == values[k] ** 2 for k in range(len(values) - 1)):
                best = max(best, size)
    return best
