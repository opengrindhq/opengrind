def maximum_top(nums: list[int], k: int) -> int:
    n = len(nums)
    if k == 0:
        return nums[0]
    if n == 1:
        return -1 if k % 2 == 1 else nums[0]
    if k > n:
        return max(nums)
    # Only considers putting a number back; forgets that taking off k numbers can leave a number on top.
    return max(nums[: k - 1], default=-1)
