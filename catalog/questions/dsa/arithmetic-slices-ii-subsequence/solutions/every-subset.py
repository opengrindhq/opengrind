from itertools import combinations


def number_of_arithmetic_slices(nums: list[int]) -> int:
    n = len(nums)
    count = 0
    # Try every set of at least three positions, and keep the ones whose values are in equal steps.
    for size in range(3, n + 1):
        for picked in combinations(range(n), size):
            steps = [nums[picked[k + 1]] - nums[picked[k]] for k in range(size - 1)]
            if all(step == steps[0] for step in steps):
                count += 1
    return count
