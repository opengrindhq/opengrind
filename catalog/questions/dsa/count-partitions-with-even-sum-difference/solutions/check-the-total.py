def count_partitions(nums: list[int]) -> int:
    total = 0
    for num in nums:
        total += num
    # The difference is the total minus the right sum twice, so it is even exactly when the total is.
    return len(nums) - 1 if total % 2 == 0 else 0
