from bisect import bisect_right
from itertools import accumulate


def min_operations(nums: list[int], queries: list[int]) -> list[int]:
    values = sorted(nums)
    n = len(values)
    prefix = [0, *accumulate(values)]
    total = prefix[n]
    answers = []
    for target in queries:
        at_or_below = bisect_right(values, target)
        below = target * at_or_below - prefix[at_or_below]
        above = (total - prefix[at_or_below]) - target * (n - at_or_below)
        answers.append(below + above)
    return answers
