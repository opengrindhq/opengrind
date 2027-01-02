def waste(nums, start, end):
    # The times start to end - 1 share one size, the largest need among them.
    size = 0
    need = 0
    for t in range(start, end):
        size = max(size, nums[t])
        need += nums[t]
    return size * (end - start) - need


def least(nums, start, left):
    # Least waste for the times from start on, with this many resizes left.
    whole = waste(nums, start, len(nums))
    if left == 0:
        return whole
    best = whole
    for end in range(start + 1, len(nums)):
        first = waste(nums, start, end)
        rest = least(nums, end, left - 1)
        total = first + rest
        best = min(best, total)
    return best


def min_space_wasted_k_resizing(nums, k):
    return least(nums, 0, k)
