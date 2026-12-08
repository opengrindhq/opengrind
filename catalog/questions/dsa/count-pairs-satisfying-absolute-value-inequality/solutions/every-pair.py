def count_pairs(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for i in range(n):
        for j in range(i + 1, n):
            x, y = nums[i], nums[j]
            small = min(abs(x - y), abs(x + y)) <= min(abs(x), abs(y))
            large = max(abs(x - y), abs(x + y)) >= max(abs(x), abs(y))
            if small and large:
                total += 1
    return total
