def max_operations(nums: list[int], k: int) -> int:
    ordered = sorted(nums)
    low, high = 0, len(ordered) - 1
    operations = 0
    while low < high:
        total = ordered[low] + ordered[high]
        if total == k:
            operations += 1
            low += 1
            high -= 1
        elif total < k:
            low += 1
        else:
            high -= 1
    return operations
