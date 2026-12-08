def count_max_or_subsets(nums: list[int]) -> int:
    n = len(nums)
    best, count = 0, 0
    for mask in range(1, 1 << n):
        total = 0
        for i in range(n):
            if (mask >> i) & 1:
                total |= nums[i]
        if total > best:
            best, count = total, 1
        elif total == best:
            count += 1
    return count
