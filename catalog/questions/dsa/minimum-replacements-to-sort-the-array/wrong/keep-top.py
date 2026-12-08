def minimum_replacement(nums: list[int]) -> int:
    # Wrong on purpose: after cutting, the limit stays at the whole value instead of the smallest piece.
    ops = 0
    limit = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        x = nums[i]
        if x <= limit:
            limit = x
        else:
            parts = -(-x // limit)
            ops += parts - 1
            limit = x
    return ops
