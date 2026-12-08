def minimum_replacement(nums: list[int]) -> int:
    ops = 0
    limit = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        x = nums[i]
        if x <= limit:
            limit = x
        else:
            parts = 1
            while -(-x // parts) > limit:
                parts += 1
            ops += parts - 1
            limit = x // parts
    return ops
