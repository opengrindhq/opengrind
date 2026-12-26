def longest_monotonic_subarray(nums: list[int]) -> int:
    best = 1  # a single value is always a steady stretch
    for start in range(len(nums)):
        for end in range(start + 1, len(nums)):
            window = nums[start:end + 1]
            length = len(window)
            pairs = list(zip(window, window[1:]))
            steady = all(a < b for a, b in pairs) or all(a > b for a, b in pairs)
            if steady:
                best = max(best, length)
    return best
