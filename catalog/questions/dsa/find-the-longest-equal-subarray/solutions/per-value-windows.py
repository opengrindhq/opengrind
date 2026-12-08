def longest_equal_subarray(nums: list[int], k: int) -> int:
    positions = {}
    for i, value in enumerate(nums):
        positions.setdefault(value, []).append(i)
    best = 0
    for spots in positions.values():
        left = 0
        for right in range(len(spots)):
            # The other values between the window's ends are the deletions it needs.
            while (spots[right] - spots[left] + 1) - (right - left + 1) > k:
                left += 1
            best = max(best, right - left + 1)
    return best
