def triangle_type(nums: list[int]) -> str:
    a, b, c = nums
    total = a + b + c
    for side in nums:
        others = total - side
        # Each side must be shorter than the other two together. A flat line does not count.
        if others <= side:
            return "none"
    distinct = len(set(nums))
    if distinct == 1:
        return "equilateral"
    if distinct == 2:
        return "isosceles"
    return "scalene"
