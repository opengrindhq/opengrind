def min_operations(nums: list[int]) -> int:
    n = len(nums)
    values = sorted(set(nums))
    best = 0
    right = 0  # the first place past the values kept
    for left in range(len(values)):
        low = values[left]
        high = low + n - 1  # n numbers in a row, counting low itself
        # A later start reaches at least as far, so right carries on from where it was.
        while right < len(values) and values[right] <= high:
            right += 1
        kept = right - left
        best = max(best, kept)
    return n - best
