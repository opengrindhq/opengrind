def floor_and_ceil(nums: list[int], x: int) -> list[int]:
    # Wrong on purpose: the ceiling is taken as the first value strictly above x.
    floor = -1
    ceil = -1
    for v in nums:
        if v <= x:
            floor = v
        if v > x and ceil == -1:
            ceil = v
    return [floor, ceil]
