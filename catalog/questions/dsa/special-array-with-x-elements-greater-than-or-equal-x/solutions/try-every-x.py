def special_array(nums: list[int]) -> int:
    n = len(nums)
    for x in range(n, -1, -1):
        reached = sum(1 for v in nums if v >= x)  # values at least x
        if reached == x:
            return x
    return -1
