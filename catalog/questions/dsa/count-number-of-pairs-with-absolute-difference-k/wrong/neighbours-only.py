def count_k_difference(nums: list[int], k: int) -> int:
    # Wrong on purpose: only neighbouring positions are compared.
    return sum(1 for i in range(len(nums) - 1) if abs(nums[i] - nums[i + 1]) == k)
