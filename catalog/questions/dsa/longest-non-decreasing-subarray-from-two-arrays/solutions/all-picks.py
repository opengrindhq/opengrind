from itertools import product


def max_non_decreasing_length(nums1: list[int], nums2: list[int]) -> int:
    best = 0
    for picks in product((0, 1), repeat=len(nums1)):
        values = [nums2[i] if pick else nums1[i] for i, pick in enumerate(picks)]
        run, prev = 0, None
        for v in values:
            run = run + 1 if prev is not None and prev <= v else 1
            prev = v
            best = max(best, run)
    return best
