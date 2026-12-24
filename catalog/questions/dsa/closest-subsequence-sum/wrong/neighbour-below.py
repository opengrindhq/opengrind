from bisect import bisect_left


def subset_sums(values):
    sums = [0]
    for x in values:
        sums += [s + x for s in sums]
    return sums


def min_abs_difference(nums, goal):
    # Wrong on purpose: for each left sum it checks only the right sum at the insertion point, never the one just below.
    half = len(nums) // 2
    right = sorted(subset_sums(nums[half:]))
    best = abs(goal)
    for s in subset_sums(nums[:half]):
        need = goal - s
        k = bisect_left(right, need)
        if k < len(right):
            gap = abs(s + right[k] - goal)
            best = min(best, gap)
    return best
