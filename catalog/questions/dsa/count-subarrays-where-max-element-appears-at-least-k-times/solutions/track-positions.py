def count_subarrays(nums: list[int], k: int) -> int:
    top = max(nums)
    positions = []
    total = 0
    for end, value in enumerate(nums):
        if value == top:
            positions.append(end)
        if len(positions) >= k:
            # Any start at or before the k-th newest copy gives a subarray that ends here with k copies.
            total += positions[-k] + 1
    return total
