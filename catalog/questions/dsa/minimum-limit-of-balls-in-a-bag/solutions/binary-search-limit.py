def minimum_size(nums: list[int], max_operations: int) -> int:
    def splits_needed(limit):
        # A bag cut into pieces of at most limit balls needs (bag - 1) // limit splits.
        return sum((bag - 1) // limit for bag in nums)

    low, high = 1, max(nums)
    while low < high:
        mid = (low + high) // 2
        needed = splits_needed(mid)
        if needed <= max_operations:
            high = mid  # mid fits, so every bigger limit does too; mid may still be the smallest
        else:
            low = mid + 1  # mid needs too many splits, so every smaller limit does too
    return low
