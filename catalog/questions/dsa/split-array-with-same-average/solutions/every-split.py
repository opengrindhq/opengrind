def split_array_same_average(nums: list[int]) -> bool:
    n = len(nums)
    total = sum(nums)
    # Each mask picks group A. The averages match exactly when part / size == total / n.
    for mask in range(1, (1 << n) - 1):
        size = 0
        part = 0
        for i in range(n):
            if (mask >> i) & 1:
                size += 1
                part += nums[i]
        # The same test multiplied out, so nothing is rounded.
        scaled = part * n
        needed = total * size
        if scaled == needed:
            return True
    return False
