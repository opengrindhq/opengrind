def triangle_type(nums: list[int]) -> str:
    # Wrong on purpose: names the triangle from the equal sides and never checks that the sides can meet.
    a, b, c = nums
    if a == b == c:
        return "equilateral"
    if a == b or b == c or a == c:
        return "isosceles"
    return "scalene"
