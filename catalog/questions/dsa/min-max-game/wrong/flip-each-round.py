def min_max_game(nums: list[int]) -> int:
    # Wrong on purpose: every pair in a round takes the same side, and the side flips from round to round.
    rounds = 0
    while len(nums) > 1:
        pick = min if rounds % 2 == 0 else max
        nums = [pick(nums[2 * i], nums[2 * i + 1]) for i in range(len(nums) // 2)]
        rounds += 1
    return nums[0]
