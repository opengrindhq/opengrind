def minimum_size(nums: list[int], max_operations: int) -> int:
    # The largest bag as the limit needs no split, so some limit always fits.
    for limit in range(1, max(nums) + 1):
        # A bag cut into pieces of at most limit balls needs (bag - 1) // limit splits.
        needed = sum((bag - 1) // limit for bag in nums)
        if needed <= max_operations:
            return limit
