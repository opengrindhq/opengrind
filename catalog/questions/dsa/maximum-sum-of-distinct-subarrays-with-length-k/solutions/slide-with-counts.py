def maximum_subarray_sum(nums: list[int], k: int) -> int:
    counts = {}  # how many times each value appears in the window
    total = 0
    best = 0
    for i, value in enumerate(nums):
        counts[value] = counts.get(value, 0) + 1
        total += value
        if i >= k:
            # The window is k long again once the value that falls out is removed.
            leaving = nums[i - k]
            total -= leaving
            counts[leaving] -= 1
            if counts[leaving] == 0:
                del counts[leaving]
        # The window is all different exactly when it holds k distinct values.
        if len(counts) == k:
            best = max(best, total)
    return best
