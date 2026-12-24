def max_operations(nums: list[int], k: int) -> int:
    ordered = sorted(nums)
    low, high = 0, len(ordered) - 1
    operations = 0
    while low < high:
        small, large = ordered[low], ordered[high]
        total = small + large
        if total == k:
            operations += 1
            low += 1
            high -= 1
        elif total < k:
            low += 1  # small is short of k even with the largest number left
        else:
            high -= 1  # large is over k even with the smallest number left
    return operations
