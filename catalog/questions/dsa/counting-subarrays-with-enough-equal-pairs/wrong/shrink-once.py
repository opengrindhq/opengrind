def count_good(nums: list[int], k: int) -> int:
    # Wrong on purpose: the left end moves at most one step per right end, so it can fall behind.
    counts = {}
    pairs = 0
    total = 0
    left = 0
    for right, value in enumerate(nums):
        pairs += counts.get(value, 0)
        counts[value] = counts.get(value, 0) + 1
        if pairs - (counts[nums[left]] - 1) >= k:
            outgoing = nums[left]
            pairs -= counts[outgoing] - 1
            counts[outgoing] -= 1
            left += 1
        if pairs >= k:
            total += left + 1
    return total
