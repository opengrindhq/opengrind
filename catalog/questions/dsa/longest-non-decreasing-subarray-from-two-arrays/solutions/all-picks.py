from itertools import product


def max_non_decreasing_length(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    # picks[i] is 0 to take nums1[i], and 1 to take nums2[i].
    for picks in product((0, 1), repeat=len(nums1)):
        values = [nums2[i] if pick else nums1[i] for i, pick in enumerate(picks)]
        longest = run = 1
        for i in range(1, len(values)):
            run = run + 1 if values[i - 1] <= values[i] else 1
            longest = max(longest, run)
        best = max(best, longest)
    return best
