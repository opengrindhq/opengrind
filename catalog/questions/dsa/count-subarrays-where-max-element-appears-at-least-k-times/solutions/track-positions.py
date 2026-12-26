def count_subarrays(nums: list[int], k: int) -> int:
    top = max(nums)
    positions = []
    total = 0
    for end, value in enumerate(nums):
        if value == top:
            positions.append(end)
        if len(positions) >= k:
            # Any start at or before the k-th newest copy gives a subarray that ends here with at least k copies.
            kth = positions[-k]
            starts = kth + 1
            total += starts
    return total
