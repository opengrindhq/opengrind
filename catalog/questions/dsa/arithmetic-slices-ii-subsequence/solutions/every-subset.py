from itertools import combinations


def number_of_arithmetic_slices(nums: list[int]) -> int:
    # Try every set of positions with at least three values, and keep the ones in equal steps.
    count = 0
    for size in range(3, len(nums) + 1):
        for picked in combinations(nums, size):
            gap = picked[1] - picked[0]
            if all(picked[k + 1] - picked[k] == gap for k in range(size - 1)):
                count += 1
    return count
