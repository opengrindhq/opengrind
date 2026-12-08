def floor_and_ceil(nums: list[int], x: int) -> list[int]:
    floor = -1
    ceil = -1
    for v in nums:
        if v <= x:
            floor = v
        if v >= x and ceil == -1:
            ceil = v
    return [floor, ceil]
