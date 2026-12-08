def check(nums: list[int]) -> bool:
    n = len(nums)
    drops = 0
    for i in range(n):
        # The last pair wraps around to the first value, because a shift moves the join there.
        if nums[i] > nums[(i + 1) % n]:
            drops += 1
    return drops <= 1
