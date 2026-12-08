from itertools import combinations


def largest_divisible_subset(nums: list[int]) -> list[int]:
    best: list[int] = []
    for size in range(1, len(nums) + 1):
        for combo in combinations(nums, size):
            if len(combo) > len(best) and all(a % b == 0 or b % a == 0 for a, b in combinations(combo, 2)):
                best = list(combo)
    return best
