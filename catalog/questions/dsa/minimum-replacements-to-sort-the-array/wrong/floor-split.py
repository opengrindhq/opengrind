def minimum_replacement(nums: list[int]) -> int:
    # Wrong on purpose: rounds the piece count down, so a cut piece can still be too big.
    ops = 0
    limit = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        x = nums[i]
        if x <= limit:
            limit = x
        else:
            parts = x // limit
            ops += parts - 1
            limit = x // parts
    return ops
