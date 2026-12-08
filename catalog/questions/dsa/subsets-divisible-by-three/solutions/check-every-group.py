from itertools import combinations


def count_groups(nums: list[int]) -> int:
    total = 0
    for size in (2, 3):
        for group in combinations(nums, size):
            if sum(group) % 3 == 0:
                total += 1
    return total
