def minimum_size(nums: list[int], max_operations: int) -> int:
    limit = 1
    while True:
        # A bag cut into pieces of at most limit balls needs (bag - 1) // limit splits.
        needed = sum((bag - 1) // limit for bag in nums)
        if needed <= max_operations:
            return limit
        limit += 1  # by the largest bag no split is needed, which always fits
