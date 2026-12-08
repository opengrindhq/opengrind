def minimum_size(nums: list[int], max_operations: int) -> int:
    def splits_needed(limit):
        # A bag of size a split into pieces of at most limit needs (a - 1) // limit splits.
        return sum((bag - 1) // limit for bag in nums)

    low, high = 1, max(nums)
    while low < high:
        mid = (low + high) // 2
        if splits_needed(mid) <= max_operations:
            high = mid
        else:
            low = mid + 1
    return low
