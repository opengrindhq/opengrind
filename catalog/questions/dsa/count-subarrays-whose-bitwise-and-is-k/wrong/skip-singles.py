def count_subarrays(nums: list[int], k: int) -> int:
    # Wrong on purpose: the inner scan starts one position late, so one-value subarrays are never counted.
    total = 0
    for start in range(len(nums)):
        acc = nums[start]
        for end in range(start + 1, len(nums)):
            acc &= nums[end]
            if acc == k:
                total += 1
    return total
