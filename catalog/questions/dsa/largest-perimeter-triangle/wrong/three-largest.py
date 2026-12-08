def largest_perimeter(nums: list[int]) -> int:
    # Wrong on purpose: only the three largest sides are ever tried.
    a, b, c = sorted(nums)[-3:]
    return a + b + c if a + b > c else 0
