def find_non_min_or_max(nums: list[int]) -> int:
    low, high = min(nums), max(nums)
    for x in nums:
        # Strictly between the two: neither the smallest nor the largest.
        if low < x < high:
            return x
    return -1
