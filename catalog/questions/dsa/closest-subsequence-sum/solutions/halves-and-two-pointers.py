def subset_sums(values):
    sums = [0]
    for x in values:
        sums += [s + x for s in sums]
    return sums


def min_abs_difference(nums, goal):
    half = len(nums) // 2
    left = sorted(subset_sums(nums[:half]))
    right = sorted(subset_sums(nums[half:]))
    best = abs(goal)
    i, j = 0, len(right) - 1
    while i < len(left) and j >= 0:
        from_left, from_right = left[i], right[j]
        total = from_left + from_right
        gap = abs(total - goal)
        best = min(best, gap)
        if total < goal:
            i += 1
        elif total > goal:
            j -= 1
        else:
            break
    return best
