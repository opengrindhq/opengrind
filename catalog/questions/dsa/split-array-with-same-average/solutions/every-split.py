def split_array_same_average(nums: list[int]) -> bool:
    n = len(nums)
    total = sum(nums)
    # Each mask picks one group. Its average equals the other group's average exactly when part * n == total * size.
    for mask in range(1, (1 << n) - 1):
        size = 0
        part = 0
        for i in range(n):
            if (mask >> i) & 1:
                size += 1
                part += nums[i]
        if part * n == total * size:
            return True
    return False
