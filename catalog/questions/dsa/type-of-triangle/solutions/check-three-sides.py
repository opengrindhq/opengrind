def triangle_type(nums: list[int]) -> str:
    a, b, c = nums
    if a + b <= c or b + c <= a or a + c <= b:
        return "none"
    distinct = len(set(nums))
    if distinct == 1:
        return "equilateral"
    if distinct == 2:
        return "isosceles"
    return "scalene"
