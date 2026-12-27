def longest_equal_subarray(nums: list[int], k: int) -> int:
    positions = {}
    for i, num in enumerate(nums):
        positions.setdefault(num, []).append(i)
    best = 0
    for value, spots in positions.items():
        left = 0
        for right in range(len(spots)):
            kept = right - left + 1
            deleted = spots[right] - spots[left] + 1 - kept  # the other values in the stretch
            while deleted > k:
                left += 1
                kept = right - left + 1
                deleted = spots[right] - spots[left] + 1 - kept
            best = max(best, kept)
    return best
