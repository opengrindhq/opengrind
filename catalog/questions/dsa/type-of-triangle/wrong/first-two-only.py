def triangle_type(nums: list[int]) -> str:
    # Wrong on purpose: checks only that the third side is shorter than the first two together.
    a, b, c = nums
    if a + b <= c:
        return "none"
    distinct = len(set(nums))
    if distinct == 1:
        return "equilateral"
    if distinct == 2:
        return "isosceles"
    return "scalene"
