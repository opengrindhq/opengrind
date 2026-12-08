def minimum_size(nums: list[int], max_operations: int) -> int:
    limit = 1
    while True:
        # A bag of size a split into pieces of at most limit needs (a - 1) // limit splits.
        if sum((bag - 1) // limit for bag in nums) <= max_operations:
            return limit
        limit += 1
