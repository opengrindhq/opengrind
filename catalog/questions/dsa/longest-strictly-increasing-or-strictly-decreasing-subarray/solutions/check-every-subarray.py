def longest_monotonic_subarray(nums: list[int]) -> int:
    best = 1
    for start in range(len(nums)):
        for end in range(start + 1, len(nums)):
            window = nums[start:end + 1]
            pairs = list(zip(window, window[1:]))
            if all(a < b for a, b in pairs) or all(a > b for a, b in pairs):
                best = max(best, len(window))
    return best
