def minimum_size(nums: list[int], max_operations: int) -> int:
    # Wrong on purpose: rounds the splits down from a // limit, so a bag that divides evenly costs one split too many.
    low, high = 1, max(nums)
    while low < high:
        mid = (low + high) // 2
        if sum(bag // mid for bag in nums) <= max_operations:
            high = mid
        else:
            low = mid + 1
    return low
