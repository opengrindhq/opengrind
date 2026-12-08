def max_increasing_product(nums: list[int]) -> int:
    best = max_here = min_here = nums[0]
    for i in range(1, len(nums)):
        x = nums[i]
        if x > nums[i - 1]:
            a, b, c = x, max_here * x, min_here * x
            max_here, min_here = max(a, b, c), min(a, b, c)
        else:
            max_here = min_here = x
        best = max(best, max_here)
    return best
