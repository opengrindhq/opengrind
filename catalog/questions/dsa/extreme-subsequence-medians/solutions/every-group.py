from itertools import combinations


def extreme_medians(nums: list[int], k: int) -> list[int]:
    n = len(nums)
    slot = (k - 1) // 2  # where the median sits in a sorted group, counting from 0
    largest = -10**9
    smallest = 10**9
    for picked in combinations(range(n), k):  # positions in nums of the chosen numbers
        group = sorted(nums[i] for i in picked)
        median = group[slot]
        largest = max(largest, median)
        smallest = min(smallest, median)
    return [largest, smallest]
