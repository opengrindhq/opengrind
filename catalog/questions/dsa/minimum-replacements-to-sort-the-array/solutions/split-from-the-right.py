def minimum_replacement(nums: list[int]) -> int:
    ops = 0
    limit = nums[-1]
    for i in range(len(nums) - 2, -1, -1):
        x = nums[i]
        if x <= limit:
            limit = x
        else:
            # The fewest pieces that each fit under the limit: x / limit, rounded up.
            parts = -(-x // limit)
            cuts = parts - 1
            ops += cuts
            # Cut evenly, so the smallest piece is as large as it can be.
            limit = x // parts
    return ops
