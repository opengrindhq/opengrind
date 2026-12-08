def minimum_replacement(nums: list[int]) -> int:
    ops = 0
    limit = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        x = nums[i]
        if x <= limit:
            limit = x
        else:
            # The fewest pieces that each fit under the limit, cut as evenly as possible.
            parts = -(-x // limit)
            ops += parts - 1
            limit = x // parts
    return ops
