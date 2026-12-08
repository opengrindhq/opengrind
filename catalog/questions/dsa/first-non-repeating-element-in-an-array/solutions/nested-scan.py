def first_unique(nums: list[int]) -> int:
    for x in nums:
        if sum(1 for y in nums if y == x) == 1:
            return x
    return -1
