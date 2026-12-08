def can_partition_k_subsets(nums: list[int], k: int) -> bool:
    # Wrong on purpose: only the divisibility of the total is checked.
    return sum(nums) % k == 0
