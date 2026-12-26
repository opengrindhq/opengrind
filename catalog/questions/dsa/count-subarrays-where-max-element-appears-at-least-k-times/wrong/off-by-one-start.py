def count_subarrays(nums: list[int], k: int) -> int:
    # Wrong on purpose: counts starts strictly before the k-th newest copy, so the start on it is missed.
    top = max(nums)
    positions = []
    total = 0
    for end, value in enumerate(nums):
        if value == top:
            positions.append(end)
        if len(positions) >= k:
            kth = positions[-k]
            starts = kth
            total += starts
    return total
