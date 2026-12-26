from itertools import combinations


def longest_square_streak(nums: list[int]) -> int:
    best = -1
    for size in range(2, len(nums) + 1):
        for picked in combinations(nums, size):
            values = sorted(picked)
            # What each value after the first has to be.
            squares = [value * value for value in values[:-1]]
            works = values[1:] == squares
            if works:
                best = max(best, size)
    return best
