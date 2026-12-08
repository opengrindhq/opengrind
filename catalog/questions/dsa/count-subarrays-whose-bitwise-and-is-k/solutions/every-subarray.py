def count_subarrays(nums: list[int], k: int) -> int:
    total = 0
    for start in range(len(nums)):
        acc = nums[start]
        for end in range(start, len(nums)):
            acc &= nums[end]
            if acc == k:
                total += 1
    return total
