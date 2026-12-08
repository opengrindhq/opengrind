def can_partition(nums: list[int]) -> bool:
    # Wrong on purpose: only checks that the total is even.
    return sum(nums) % 2 == 0
