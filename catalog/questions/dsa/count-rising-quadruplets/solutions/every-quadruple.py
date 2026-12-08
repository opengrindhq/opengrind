from itertools import combinations


def count_rising_quadruplets(nums: list[int]) -> int:
    # Try every group of four positions and check the pattern.
    total = 0
    for i, j, k, l in combinations(range(len(nums)), 4):
        if nums[i] < nums[k] < nums[j] < nums[l]:
            total += 1
    return total
