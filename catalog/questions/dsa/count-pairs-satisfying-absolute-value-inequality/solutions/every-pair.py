def count_pairs(nums: list[int]) -> int:
    total = 0
    n = len(nums)
    for i in range(n - 1):
        for j in range(i + 1, n):
            x, y = nums[i], nums[j]
            near = min(abs(x - y), abs(x + y))
            far = max(abs(x - y), abs(x + y))
            smaller = min(abs(x), abs(y))
            larger = max(abs(x), abs(y))
            if near <= smaller and far >= larger:
                total += 1
    return total
